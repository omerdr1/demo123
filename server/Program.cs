using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using WebSocketSignalRComparison.Hubs;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSignalR();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://127.0.0.1:5501", "http://localhost:5501", "null") // Allow "null" for local file opening
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();

// Serve static files from the client directory
var clientPath = Path.Combine(Directory.GetCurrentDirectory(), "..", "client");
if (Directory.Exists(clientPath))
{
    app.UseFileServer(new FileServerOptions
    {
        FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(Path.GetFullPath(clientPath)),
        RequestPath = "",
        EnableDirectoryBrowsing = true
    });
}

// SignalR Hub
app.MapHub<ChatHub>("/signalr-hub");

// --- WebSocket Broadcast ---
// Tüm aktif WebSocket bağlantılarını tutan thread-safe koleksiyon.
// Key: bağlantıya ait benzersiz ID, Value: WebSocket nesnesi.
var _clients = new ConcurrentDictionary<string, WebSocket>();

app.UseWebSockets();
app.Map("/ws", async context =>
{
    if (context.WebSockets.IsWebSocketRequest)
    {
        using var webSocket = await context.WebSockets.AcceptWebSocketAsync();

        // Yeni bağlantıyı listeye ekle
        var clientId = Guid.NewGuid().ToString();
        _clients.TryAdd(clientId, webSocket);

        await Broadcast(webSocket, clientId, _clients);

        // Bağlantı kapandığında listeden çıkar
        _clients.TryRemove(clientId, out _);
    }
    else
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
    }
});

app.Run();

// Gelen mesajı tüm bağlı istemcilere iletir.
async Task Broadcast(WebSocket sender, string senderId, ConcurrentDictionary<string, WebSocket> clients)
{
    var buffer = new byte[1024 * 4];
    var receiveResult = await sender.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);

    while (!receiveResult.CloseStatus.HasValue)
    {
        var message = new ArraySegment<byte>(buffer, 0, receiveResult.Count);

        // Listedeki her açık bağlantıya mesajı gönder
        foreach (var (id, client) in clients)
        {
            if (client.State == WebSocketState.Open)
            {
                await client.SendAsync(message, receiveResult.MessageType, receiveResult.EndOfMessage, CancellationToken.None);
            }
        }

        receiveResult = await sender.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
    }

    await sender.CloseAsync(receiveResult.CloseStatus.Value, receiveResult.CloseStatusDescription, CancellationToken.None);
}

using Microsoft.AspNetCore.SignalR;

namespace WebSocketSignalRComparison.Hubs;

public class ChatHub : Hub
{
    // Herkese yayın (mevcut)
    public async Task SendMessage(string user, string message)
    {
        await Clients.All.SendAsync("ReceiveMessage", user, message);
    }

    // --- Grup Mesajlaşma ---

    // İstemciyi belirtilen gruba ekler
    public async Task JoinGroup(string groupName)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
        // Sadece bu gruptakilere bildir
        await Clients.Group(groupName).SendAsync("SystemMessage", $"{Context.ConnectionId[..8]}... '{groupName}' grubuna katıldı.");
    }

    // İstemciyi gruptan çıkarır
    public async Task LeaveGroup(string groupName)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
        await Clients.Group(groupName).SendAsync("SystemMessage", $"{Context.ConnectionId[..8]}... '{groupName}' grubundan ayrıldı.");
    }

    // Sadece belirtilen gruba mesaj gönderir
    public async Task SendGroupMessage(string groupName, string user, string message)
    {
        await Clients.Group(groupName).SendAsync("ReceiveGroupMessage", groupName, user, message);
    }
}

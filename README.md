# SignalR vs WebSocket Comparison

This project demonstrates the differences between raw WebSocket implementation and SignalR in a .NET ASP.NET Core environment.

## Key Differences

| Feature | Raw WebSocket | SignalR |
| :--- | :--- | :--- |
| **Connection** | Manual handshake handling (low-level). | Automatic negotiation (uses WebSockets, SSE, or Long Polling). |
| **Reconnection** | Must be implemented manually on client. | Built-in automatic reconnection. |
| **Protocol** | Raw bytes/text frames. | Hub Protocol (RPC style), supports JSON/MessagePack. |
| **Group/User Management** | Must be implemented manually. | Built-in `Groups`, `Users`, `Clients` abstractions. |
| **Scalability** | Manual implementation (e.g. via Redis pub/sub). | Built-in backplane support (Redis, Azure SignalR Service). |

## Project Structure

- `server/`: ASP.NET Core Web API project.
  - `Program.cs`: Contains the WebSocket middleware and SignalR Hub configuration.
  - `Hubs/ChatHub.cs`: The SignalR Hub class.
- `client/`: Static HTML/JS files.
  - `index.html`: Entry point.
  - `websocket.html`: Raw WebSocket client.
  - `signalr.html`: SignalR client (uses `@microsoft/signalr`).

## How to Run

1.  **Start the Server**:
    navigate to the `server` directory and run:
    ```bash
    dotnet run --urls=http://localhost:5000
    ```

### Visual Studio ile Çalıştırma
1.  **Projeyi Açın**: Visual Studio'yu başlatın ve `server/WebSocketSignalRComparison.csproj` dosyasını açın.
2.  **Başlatma Profili**: Üst menüden başlatma profilinin `http` veya `WebSocketSignalRComparison` olarak seçili olduğundan emin olun (IIS Express yerine).
3.  **Çalıştırın**: `F5` tuşuna basın veya "Başlat" butonuna tıklayın.
4.  **İstemci**: Tarayıcınızda otomatik olarak açılmazsa, `http://localhost:5000` adresine gidin.

2.  **Open the Client**:
    Open `client/index.html` in your browser. You can modify the URL in the browser address bar to point to the file path, or serve it using a static file server.

3.  **Test**:
    -   **WebSocket**: Open `websocket.html` in multiple tabs. Send messages; they are echoed back (implementation is simple echo for this demo).
    -   **SignalR**: Open `signalr.html` in multiple tabs. Message sent from one tab will be broadcast to all other connected tabs.

## Code Highlights

### WebSocket (Raw)
Requires manual loop for receiving messages:
```csharp
// Program.cs
while (!result.CloseStatus.HasValue)
{
    await webSocket.SendAsync(...); // Manual send
    result = await webSocket.ReceiveAsync(...); // Manual receive
}
```

### SignalR (High Level)
Simple RPC method call:
```csharp
// ChatHub.cs
public async Task SendMessage(string user, string message)
{
    await Clients.All.SendAsync("ReceiveMessage", user, message);
}
```

using System.Collections.Concurrent;
using System.Net.WebSockets;

public class WebSocketBroadcaster
{
    private readonly ConcurrentDictionary<string, WebSocket> _clients = new();

    public async Task HandleConnectionAsync(WebSocket webSocket)
    {
        var clientId = Guid.NewGuid().ToString();
        _clients.TryAdd(clientId, webSocket);

        var buffer = new byte[1024 * 4];
        try
        {
            while (webSocket.State == WebSocketState.Open)
            {
                var result = await webSocket.ReceiveAsync(buffer, CancellationToken.None);
                if (result.MessageType == WebSocketMessageType.Close)
                    break;
            }
        }
        finally
        {
            _clients.TryRemove(clientId, out _);
            if (webSocket.State == WebSocketState.Open)
                await webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closed", CancellationToken.None);
        }
    }

    public async Task BroadcastAsync(byte[] data, WebSocketMessageType type)
    {
        foreach (var (id, ws) in _clients)
        {
            if (ws.State == WebSocketState.Open)
                await ws.SendAsync(data, type, endOfMessage: true, CancellationToken.None);
            else
                _clients.TryRemove(id, out _);
        }
    }
}
using System.Net.WebSockets;
using System.Text;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class StreamController : ControllerBase
{
    private readonly WebSocketBroadcaster _broadcaster;

    public StreamController(WebSocketBroadcaster broadcaster)
    {
        _broadcaster = broadcaster;
    }

    // Open in browser: https://api.yourdomain.com/test (or http://localhost:5050/test)
    [HttpGet("/ws-test")]
    public async Task<IActionResult> TestBroadcast()
    {
        var message = $"Test message at {DateTime.UtcNow:HH:mm:ss}";
        var bytes = Encoding.UTF8.GetBytes(message);

        await _broadcaster.BroadcastAsync(bytes, WebSocketMessageType.Text);

        return Ok($"Sent: {message}");
    }

    [HttpGet("/ws")]
    public async Task Connect()
    {
        if (!HttpContext.WebSockets.IsWebSocketRequest)
        {
            HttpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
            return;
        }

        using var webSocket = await HttpContext.WebSockets.AcceptWebSocketAsync();
        await _broadcaster.HandleConnectionAsync(webSocket);
    }

    [HttpPost("push")]
    public async Task<IActionResult> PushFromEsp()
    {
        using var reader = new StreamReader(Request.Body);
        var payload = await reader.ReadToEndAsync();

        var bytes = Encoding.UTF8.GetBytes(payload);
        await _broadcaster.BroadcastAsync(bytes, WebSocketMessageType.Text);

        return Ok();
    }
}




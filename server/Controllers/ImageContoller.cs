using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using System.Net.WebSockets;

namespace server.Controllers;

[ApiController]
[Route("[controller]")]
public class ImageController : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly WebSocketBroadcaster _broadcaster;

    public ImageController(IHttpClientFactory httpClientFactory, WebSocketBroadcaster broadcaster)
    {
        _httpClientFactory = httpClientFactory;
        _broadcaster = broadcaster;
    }
    [HttpGet("/test")]
    public async Task<IActionResult> Test()
    {
        var payload = new { message = "test tego typu" };
        var bytes = JsonSerializer.SerializeToUtf8Bytes(payload);

        await _broadcaster.BroadcastAsync(bytes, WebSocketMessageType.Text);

        return Ok(new { message = "test tego typu benc" });
    }

    [HttpPost("/upload")]
    public async Task<IActionResult> UploadFile(IFormFile image) // Changed from 'file' to 'image'
    {
        if (image == null || image.Length == 0)
            return BadRequest("No file uploaded.");

        using (var stream = image.OpenReadStream())
        {
            using (var content = new MultipartFormDataContent())
            {
                var streamContent = new StreamContent(stream);
                content.Add(streamContent, "image", image.FileName);

                var client = _httpClientFactory.CreateClient();
                var pythonUrl = Environment.GetEnvironmentVariable("PYTHON_SERVICE_URL") ?? "http://localhost:5000";
                var res = await client.PostAsync($"{pythonUrl.TrimEnd('/')}/detect", content);

                if (res.IsSuccessStatusCode)
                {
                    var result = await res.Content.ReadAsStringAsync();
                    return Content(result, "application/json");
                }
            }
        }

        return StatusCode(500, "Error while sending for YOLO");
    }
}
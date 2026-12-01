using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace server.Controllers;

[ApiController]
[Route("[controller]")]
public class ImageController : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory;
    public ImageController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }
    [HttpGet("/test")]
    public async Task<IActionResult> Test()
    {
        return Ok(new { message = "test" });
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
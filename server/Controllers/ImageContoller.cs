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
    public async Task<IActionResult> UploadFile(IFormFile file)
    {
        using (var stream = file.OpenReadStream())
        {
            using (var content = new MultipartFormDataContent())
            {
                var streamContent = new StreamContent(stream);
                content.Add(streamContent, "image", file.FileName);

                var client = _httpClientFactory.CreateClient();
                var res = await client.PostAsync("http://localhost:5000/detect", content);

                if (res.IsSuccessStatusCode)
                {
                    var result = await res.Content.ReadAsStringAsync();
                    return Content(result, "application/json");
                }
            }
        }

        //string servicePath = "http://localhost:5000/detect";
        return StatusCode(500, "Error while sending for YOLO");
    }
}
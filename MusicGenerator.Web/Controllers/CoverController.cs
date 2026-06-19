using Microsoft.AspNetCore.Mvc;
using MusicGenerator.Web.Helpers.Cover;

namespace MusicGenerator.Web.Controllers;

[ApiController]
[Route("api/cover")]
public class CoverController : ControllerBase
{
    [HttpGet]
    public IActionResult Get(
        long seed,
        int page,
        int index,
        string title,
        string artist)
    {
        var image = CoverRenderer.Generate(
            seed,
            page,
            index,
            title,
            artist);

        return File(image, "image/png");
    }
}
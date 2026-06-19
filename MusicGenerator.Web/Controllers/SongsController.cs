using Microsoft.AspNetCore.Mvc;
using MusicGenerator.Web.Models;
using MusicGenerator.Web.Services.Interfaces;

namespace MusicGenerator.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SongsController : ControllerBase
{
    private readonly ISongGenerator _songGenerator;

    public SongsController(ISongGenerator songGenerator)
    {
        _songGenerator = songGenerator;
    }

    [HttpGet]
    public IActionResult Get(
        long seed = 12345,
        string locale = "en",
        int page = 1,
        double likes = 0)
    {
        var request = new SongRequest
        {
            Seed = seed,
            Locale = locale,
            Page = page,
            LikeAverage = likes
        };

        return Ok(_songGenerator.GenerateSongs(request));
    }
}
using Microsoft.AspNetCore.Mvc;
using MusicGenerator.Web.Services.Interfaces;
using System.Threading.Tasks;

namespace MusicGenerator.Web.Controllers;

[ApiController]
[Route("api/music")]
public class MusicController : ControllerBase
{
    private readonly IMusicGenerator _musicGenerator;

    public MusicController(IMusicGenerator musicGenerator)
    {
        _musicGenerator = musicGenerator;
    }

    [HttpGet]
    public async Task<IActionResult> Get(
        long seed,
        int page,
        int index)
    {
        // Run CPU-bound generation on thread pool to avoid blocking IO threads.
        var data = await Task.Run(() => _musicGenerator.GeneratePreview(seed, page, index));

        return File(data, "audio/wav", "preview.wav");
    }
}

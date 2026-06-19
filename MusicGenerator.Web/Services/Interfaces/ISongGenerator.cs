using MusicGenerator.Web.Models;

namespace MusicGenerator.Web.Services.Interfaces;

public interface ISongGenerator
{
    SongResponse GenerateSongs(SongRequest request);
}
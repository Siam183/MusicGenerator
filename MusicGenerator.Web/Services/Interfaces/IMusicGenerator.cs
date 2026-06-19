namespace MusicGenerator.Web.Services.Interfaces;

public interface IMusicGenerator
{
    byte[] GeneratePreview(long seed, int page, int index);
}
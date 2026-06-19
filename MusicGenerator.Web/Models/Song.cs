namespace MusicGenerator.Web.Models;
public class Song
{
    public int Index { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Artist { get; set; } = string.Empty;
    public string Album { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public int Likes { get; set; }
    public string CoverUrl { get; set; } = string.Empty;

    // Random review shown when a row is expanded.
    public string Review { get; set; } = string.Empty;
    
    // Audio preview (implemented later).
    public string PreviewUrl { get; set; } = string.Empty;
}
namespace MusicGenerator.Web.Models;
public class SongRequest
{
    public string Locale { get; set; } = "en";
    public long Seed { get; set; }
    public double LikeAverage { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
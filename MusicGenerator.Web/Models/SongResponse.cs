namespace MusicGenerator.Web.Models;
public class SongResponse
{
    public List<Song> Songs { get; set; } = new();
    public int Page { get; set; }
    public bool HasNextPage { get; set; } = true;
}
namespace MusicGenerator.Web.Helpers;

public static class AlbumGenerator
{
    private static readonly string[] Prefix =
    [
        "Echoes of",
        "Shadows of",
        "Dreams of",
        "Voices of",
        "Beyond",
        "Into",
        "Return to",
        "Songs from",
        "Memories of",
        "Tales of"
    ];

    private static readonly string[] Places =
    [
        "Tomorrow",
        "The Night",
        "The Stars",
        "Berlin",
        "The Ocean",
        "The Horizon",
        "The Fire",
        "The Rain",
        "The Sky",
        "Paradise"
    ];

    private static readonly string[] Collections =
    [
        "Greatest Hits",
        "Acoustic Sessions",
        "Live Collection",
        "Studio Sessions",
        "Midnight Sessions",
        "Deluxe Edition",
        "Unplugged",
        "The Collection",
        "Essential Tracks",
        "Lost Recordings"
    ];

    // Generates an album title or returns "Single".
    public static string Generate(Random random)
    {
        // 10% chance to be a single.
        if (random.NextDouble() < 0.10)
        {
            return "Single";
        }

        int pattern = random.Next(3);

        return pattern switch
        {
            0 => $"{Prefix[random.Next(Prefix.Length)]} {Places[random.Next(Places.Length)]}",

            1 => Collections[random.Next(Collections.Length)],

            _ => $"{SongTitleGenerator.Generate(random, "en")}"
        };
    }
}
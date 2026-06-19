namespace MusicGenerator.Web.Helpers;

public static class GenreHelper
{
    private static readonly string[] EnglishGenres =
    [
        "Alternative Rock",
        "Classic Rock",
        "Indie Rock",
        "Progressive Rock",
        "Pop",
        "Indie Pop",
        "Dream Pop",
        "Synth Pop",
        "Jazz",
        "Smooth Jazz",
        "Blues",
        "Country",
        "Folk",
        "Folk Rock",
        "Metal",
        "Progressive Metal",
        "Heavy Metal",
        "Electronic",
        "Synthwave",
        "House",
        "Techno",
        "Ambient",
        "Hip-Hop",
        "Lo-fi Hip-Hop",
        "R&B",
        "Soul",
        "Funk",
        "Disco",
        "Reggae",
        "Classical",
        "Orchestral",
        "Punk",
        "Alternative",
        "Electro Swing",
        "Dance"
    ];

    private static readonly string[] GermanGenres =
    [
        "Alternative Rock",
        "Klassischer Rock",
        "Indie Rock",
        "Progressiver Rock",
        "Pop",
        "Indie Pop",
        "Dream Pop",
        "Synth Pop",
        "Jazz",
        "Smooth Jazz",
        "Blues",
        "Country",
        "Folk",
        "Folk Rock",
        "Metal",
        "Progressive Metal",
        "Heavy Metal",
        "Elektronisch",
        "Synthwave",
        "House",
        "Techno",
        "Ambient",
        "Hip-Hop",
        "Lo-fi Hip-Hop",
        "R&B",
        "Soul",
        "Funk",
        "Disco",
        "Reggae",
        "Klassik",
        "Orchester",
        "Punk",
        "Alternative",
        "Electro Swing",
        "Dance"
    ];

    // Returns a genre matching the selected locale.
    public static string Get(Random random, string locale)
    {
        string language = locale.Split('-')[0];

        var genres = language == "de"
            ? GermanGenres
            : EnglishGenres;

        return genres[random.Next(genres.Length)];
    }
}
namespace MusicGenerator.Web.Helpers;

public static class BandNameGenerator
{
    private static readonly string[] First =
    [
        "The",
        "Neon",
        "Silent",
        "Black",
        "Golden",
        "Crystal",
        "Electric",
        "Midnight",
        "Northern",
        "Burning",
        "Lost",
        "Broken"
    ];

    private static readonly string[] Second =
    [
        "Echo",
        "Echoes",
        "Wolves",
        "Dream",
        "Dreams",
        "Storm",
        "Pulse",
        "Sky",
        "River",
        "Horizon",
        "Shadows",
        "Lights",
        "Fire",
        "Hearts",
        "Voices"
    ];

    // Generates a realistic band name.
    public static string Generate(Random random)
    {
        return $"{First[random.Next(First.Length)]} {Second[random.Next(Second.Length)]}";
    }
}
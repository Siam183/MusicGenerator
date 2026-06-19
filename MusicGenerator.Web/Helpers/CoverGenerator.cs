namespace MusicGenerator.Web.Helpers;

public static class CoverGenerator
{
    // Generates a deterministic album cover URL.
    public static string Get(Random random)
    {
        int seed = random.Next(1, 100000);

        return $"https://picsum.photos/seed/music{seed}/200";
    }
}
namespace MusicGenerator.Web.Helpers;

public static class LikeGenerator
{
    // Generates deterministic likes using a bell-curve distribution.
    public static int Generate(Random random, double averageLikes)
    {
        if (averageLikes <= 0)
        {
            return 0;
        }

        // Box-Muller transform
        double u1 = 1.0 - random.NextDouble();
        double u2 = 1.0 - random.NextDouble();

        double normal =
            Math.Sqrt(-2.0 * Math.Log(u1)) *
            Math.Cos(2.0 * Math.PI * u2);

        // Increase variation as the average grows.
        double standardDeviation = Math.Max(0.5, averageLikes * 0.35);

        int likes = (int)Math.Round(averageLikes + normal * standardDeviation);

        return Math.Max(0, likes);
    }
}
namespace MusicGenerator.Web.Helpers.Music;

public static class MelodyGenerator
{
    // Generates a deterministic melody using a musical scale.
    public static List<int> Generate(Random random)
    {
        var melody = new List<int>();

        // Randomly choose between major and minor.
        bool useMajor = random.NextDouble() < 0.5;

        var scale = useMajor
            ? MusicTheory.MajorScale
            : MusicTheory.MinorScale;

        // Start near the middle of the scale.
        int position = random.Next(scale.Length);

        // Generate 32 notes.
        for (int i = 0; i < 32; i++)
        {
            // Move up, down or stay close.
            position += random.Next(-1, 2);

            if (position < 0)
            {
                position = 0;
            }

            if (position >= scale.Length)
            {
                position = scale.Length - 1;
            }

            melody.Add(scale[position]);

            // Occasionally make a larger jump.
            if (random.NextDouble() < 0.15)
            {
                position = random.Next(scale.Length);
            }
        }

        return melody;
    }
}
namespace MusicGenerator.Web.Helpers.Music;

public static class RhythmGenerator
{
    public static int[] Generate(Random random)
    {
        int[] lengths = new int[16];

        for (int i = 0; i < lengths.Length; i++)
        {
            lengths[i] = random.Next(3) switch
            {
                0 => 120,
                1 => 240,
                _ => 480
            };
        }

        return lengths;
    }
}
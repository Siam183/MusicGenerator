namespace MusicGenerator.Web.Helpers.Music;

public static class TempoGenerator
{
    // Returns a deterministic tempo between 80 and 160 BPM.
    public static int Generate(Random random)
    {
        int[] tempos =
        [
            80,
            90,
            100,
            110,
            120,
            130,
            140,
            150,
            160
        ];

        return tempos[random.Next(tempos.Length)];
    }
}
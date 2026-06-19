namespace MusicGenerator.Web.Helpers.Music;

public static class BassGenerator
{
    // Creates a bass line following the chord roots.
    public static List<int> Generate(int[][] chords)
    {
        var bass = new List<int>();

        foreach (var chord in chords)
        {
            // Root note two octaves lower.
            bass.Add(chord[0] - 24);
        }

        return bass;
    }
}
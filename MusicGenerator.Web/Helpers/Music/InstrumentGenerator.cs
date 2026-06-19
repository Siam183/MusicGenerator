namespace MusicGenerator.Web.Helpers.Music;

public static class InstrumentGenerator
{
    public static int Generate(Random random)
    {
        int[] instruments =
        [
            0,   // Piano
            4,   // Electric Piano
            24,  // Guitar
            40,  // Violin
            48,  // Strings
            73   // Flute
        ];

        return instruments[random.Next(instruments.Length)];
    }
}
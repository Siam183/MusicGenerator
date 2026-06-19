namespace MusicGenerator.Web.Helpers.Music;

public static class ChordGenerator
{
    public static int[][] Generate(Random random)
    {
        return
        [
            new[] {60,64,67},
            new[] {65,69,72},
            new[] {67,71,74},
            new[] {60,64,67}
        ];
    }
}
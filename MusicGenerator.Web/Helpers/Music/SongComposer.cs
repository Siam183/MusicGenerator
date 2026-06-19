namespace MusicGenerator.Web.Helpers.Music;

public class SongComposition
{
    public int Tempo { get; set; }

    public List<int> Melody { get; set; } = [];

    public List<int> Bass { get; set; } = [];

    public int[][] Chords { get; set; } = [];

    public int[] Rhythm { get; set; } = [];
}

public static class SongComposer
{
    public static SongComposition Compose(Random random)
    {
        int tempo = TempoGenerator.Generate(random);

        int[][] chords = ChordGenerator.Generate(random);

        List<int> melody = MelodyGenerator.Generate(random);

        List<int> bass = BassGenerator.Generate(chords);

        int[] rhythm = RhythmGenerator.Generate(random);

        return new SongComposition
        {
            Tempo = tempo,
            Melody = melody,
            Bass = bass,
            Chords = chords,
            Rhythm = rhythm
        };
    }
}
using MusicGenerator.Web.Helpers.Localization;

namespace MusicGenerator.Web.Helpers;

public static class SongTitleGenerator
{
    // Generates a song title based on the selected locale.
    public static string Generate(Random random, string locale)
    {
        string language = locale.Split('-')[0];

        if (language == "de")
        {
            return GenerateGerman(random);
        }

        return GenerateEnglish(random);
    }

    // English title generator.
    private static string GenerateEnglish(Random random)
    {
        int pattern = random.Next(5);

        return pattern switch
        {
            // Golden Sky
            0 => $"{Word(EnglishData.Adjectives, random)} {Word(EnglishData.Nouns, random)}",

            // Echoes of Tomorrow
            1 => $"{Word(EnglishData.Nouns, random)} of {Word(EnglishData.Nouns, random)}",

            // Running Through Fire
            2 => $"{Word(EnglishData.Verbs, random)} Through {Word(EnglishData.Nouns, random)}",

            // One Last Dream
            3 => $"One Last {Word(EnglishData.Nouns, random)}",

            // Into the Night
            _ => $"Into the {Word(EnglishData.Nouns, random)}"
        };
    }

    // German title generator.
    private static string GenerateGerman(Random random)
    {
        int pattern = random.Next(3);

        return pattern switch
        {
            // Goldene Sterne
            0 => $"{Word(GermanData.Adjectives, random)} {Word(GermanData.Nouns, random)}",

            // Sterne der Nacht
            1 => $"{Word(GermanData.Nouns, random)} der {Word(GermanData.Nouns, random)}",

            // Letzte Hoffnung
            _ => $"{Word(GermanData.Adjectives, random)} {Word(GermanData.Nouns, random)}"
        };
    }

    // Returns a random word from the provided list.
    private static string Word(string[] words, Random random)
    {
        return words[random.Next(words.Length)];
    }
}
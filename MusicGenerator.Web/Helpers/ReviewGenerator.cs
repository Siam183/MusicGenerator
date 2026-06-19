namespace MusicGenerator.Web.Helpers;

public static class ReviewGenerator
{
    private static readonly string[] EnglishStarts =
    [
        "A memorable",
        "A refreshing",
        "An emotional",
        "A powerful",
        "A beautifully crafted",
        "An energetic",
        "A captivating",
        "A heartfelt",
        "A dynamic",
        "An outstanding",
        "A bold",
        "A polished",
        "A vibrant",
        "A soulful",
        "An inspiring"
    ];

    private static readonly string[] EnglishMiddles =
    [
        "album",
        "track",
        "release",
        "record",
        "single",
        "performance",
        "composition",
        "production"
    ];

    private static readonly string[] EnglishEnds =
    [
        "with unforgettable melodies.",
        "that keeps listeners engaged from start to finish.",
        "full of emotion and atmosphere.",
        "with impressive vocals and rich instrumentation.",
        "that deserves repeated listening.",
        "blending modern and classic influences.",
        "packed with memorable hooks and catchy rhythms.",
        "showcasing confident songwriting.",
        "that stands out with its unique sound.",
        "with beautiful instrumental arrangements.",
        "that leaves a lasting impression.",
        "filled with infectious energy.",
        "that balances emotion and melody perfectly.",
        "offering a fresh take on the genre.",
        "that rewards every replay with new details."
    ];

    private static readonly string[] GermanStarts =
    [
        "Ein unvergessliches",
        "Ein beeindruckendes",
        "Ein emotionales",
        "Ein kraftvolles",
        "Ein hervorragend produziertes",
        "Ein energiegeladenes",
        "Ein fesselndes",
        "Ein gefühlvolles",
        "Ein dynamisches",
        "Ein außergewöhnliches",
        "Ein modernes",
        "Ein stimmungsvolles",
        "Ein inspirierendes",
        "Ein vielseitiges",
        "Ein gelungenes"
    ];

    private static readonly string[] GermanMiddles =
    [
        "Album",
        "Lied",
        "Werk",
        "Musikstück",
        "Single",
        "Arrangement",
        "Komposition",
        "Musikprojekt"
    ];

    private static readonly string[] GermanEnds =
    [
        "mit eingängigen Melodien.",
        "das von Anfang bis Ende überzeugt.",
        "voller Gefühl und Atmosphäre.",
        "mit starken Gesangsleistungen und großartigen Instrumenten.",
        "das man immer wieder hören möchte.",
        "mit einer gelungenen Mischung aus modernen und klassischen Elementen.",
        "voller eingängiger Rhythmen und Melodien.",
        "mit hervorragendem Songwriting.",
        "das sich deutlich von der Masse abhebt.",
        "mit beeindruckenden musikalischen Arrangements.",
        "das einen bleibenden Eindruck hinterlässt.",
        "voller mitreißender Energie.",
        "das Emotion und Melodie perfekt verbindet.",
        "das dem Genre neue Impulse verleiht.",
        "das bei jedem Anhören neue Details entdecken lässt."
    ];

    // Generates a review matching the selected locale.
    public static string Generate(Random random, string locale)
    {
        string language = locale.Split('-')[0];

        var starts = language == "de"
            ? GermanStarts
            : EnglishStarts;

        var middles = language == "de"
            ? GermanMiddles
            : EnglishMiddles;

        var ends = language == "de"
            ? GermanEnds
            : EnglishEnds;

        return $"{starts[random.Next(starts.Length)]} {middles[random.Next(middles.Length)]} {ends[random.Next(ends.Length)]}";
    }
}
using Bogus;
using MusicGenerator.Web.Helpers;
using MusicGenerator.Web.Models;
using MusicGenerator.Web.Services.Interfaces;

namespace MusicGenerator.Web.Services.Implementations;

public class SongGenerator : ISongGenerator
{
    public SongResponse GenerateSongs(SongRequest request)
    {
        // Combine the user seed with the page number.
        int combinedSeed = SeedHelper.Combine(request.Seed, request.Page);

        Randomizer.Seed = new Random(combinedSeed);

        // Random source for song data.
        var contentRandom = new Random(combinedSeed);

        // Separate random source for likes.
        var likeRandom = new Random(combinedSeed + 999999);

        // Faker generates locale-specific names.
        var faker = new Faker(request.Locale);

        var response = new SongResponse
        {
            Page = request.Page
        };

        // First song index on this page.
        int startIndex = (request.Page - 1) * request.PageSize;

        for (int i = 0; i < request.PageSize; i++)
        {
            int songIndex = startIndex + i + 1;

            string title =
                SongTitleGenerator.Generate(contentRandom, request.Locale);

            string artist =
                contentRandom.NextDouble() < 0.5
                ? faker.Name.FullName()
                : BandNameGenerator.Generate(contentRandom);

            string album =
                AlbumGenerator.Generate(contentRandom);

            response.Songs.Add(new Song
            {
                Index = songIndex,

                Title = title,

                Artist = artist,

                Album = album,

                Genre = GenreHelper.Get(contentRandom, request.Locale),

                // Likes depend only on the likes generator.
                Likes = LikeGenerator.Generate(
                    likeRandom,
                    request.LikeAverage),

                CoverUrl =
                    $"/api/cover" +
                    $"?seed={request.Seed}" +
                    $"&page={request.Page}" +
                    $"&index={songIndex}" +
                    $"&title={Uri.EscapeDataString(title)}" +
                    $"&artist={Uri.EscapeDataString(artist)}"
            });
        }

        return response;
    }
}
using SkiaSharp;

namespace MusicGenerator.Web.Helpers.Cover;

public static class CoverRenderer
{
    public static byte[] Generate(
        long seed,
        int page,
        int index,
        string title,
        string artist)
    {
        var random = new Random(HashCode.Combine(seed, page, index));

        const int width = 500;
        const int height = 500;

        using var bitmap = new SKBitmap(width, height);
        using var canvas = new SKCanvas(bitmap);

        canvas.Clear(RandomColor(random));

        // Pick one of several artwork styles.
        switch (random.Next(4))
        {
            case 0:
                DrawCircles(canvas, random, width, height);
                break;

            case 1:
                DrawRectangles(canvas, random, width, height);
                break;

            case 2:
                DrawTriangles(canvas, random, width, height);
                break;

            default:
                DrawBands(canvas, random, width, height);
                break;
        }

        DrawText(canvas, title, artist);

        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);

        return data.ToArray();
    }

    private static void DrawCircles(SKCanvas canvas, Random random, int width, int height)
    {
        for (int i = 0; i < 30; i++)
        {
            using var paint = new SKPaint
            {
                Color = RandomColor(random, 180),
                IsAntialias = true
            };

            canvas.DrawCircle(
                random.Next(width),
                random.Next(height),
                random.Next(20, 120),
                paint);
        }
    }

    private static void DrawRectangles(SKCanvas canvas, Random random, int width, int height)
    {
        for (int i = 0; i < 20; i++)
        {
            using var paint = new SKPaint
            {
                Color = RandomColor(random, 170),
                IsAntialias = true
            };

            canvas.Save();

            canvas.RotateDegrees(
                random.Next(360),
                random.Next(width),
                random.Next(height));

            canvas.DrawRect(
                random.Next(width),
                random.Next(height),
                random.Next(40, 180),
                random.Next(20, 120),
                paint);

            canvas.Restore();
        }
    }

    private static void DrawTriangles(SKCanvas canvas, Random random, int width, int height)
    {
        for (int i = 0; i < 18; i++)
        {
            using var paint = new SKPaint
            {
                Color = RandomColor(random, 180),
                IsAntialias = true
            };

            using var path = new SKPath();

            path.MoveTo(random.Next(width), random.Next(height));
            path.LineTo(random.Next(width), random.Next(height));
            path.LineTo(random.Next(width), random.Next(height));
            path.Close();

            canvas.DrawPath(path, paint);
        }
    }

    private static void DrawBands(SKCanvas canvas, Random random, int width, int height)
    {
        for (int i = 0; i < 12; i++)
        {
            using var paint = new SKPaint
            {
                Color = RandomColor(random, 160)
            };

            canvas.DrawRect(
                0,
                i * 45,
                width,
                random.Next(20, 60),
                paint);
        }
    }

    private static void DrawText(SKCanvas canvas, string title, string artist)
    {
        using var shadowPaint = new SKPaint
        {
            Color = SKColors.Black.WithAlpha(170),
            IsAntialias = true
        };

        using var textPaint = new SKPaint
        {
            Color = SKColors.White,
            IsAntialias = true
        };

        using var titleFont = new SKFont
        {
            Size = 34,
            Embolden = true
        };

        using var artistFont = new SKFont
        {
            Size = 22
        };

        // Shadow
        canvas.DrawText(title, 28, 423, SKTextAlign.Left, titleFont, shadowPaint);
        canvas.DrawText(artist, 28, 463, SKTextAlign.Left, artistFont, shadowPaint);

        // Foreground
        canvas.DrawText(title, 25, 420, SKTextAlign.Left, titleFont, textPaint);
        canvas.DrawText(artist, 25, 460, SKTextAlign.Left, artistFont, textPaint);
    }

    private static SKColor RandomColor(Random random, byte alpha = 255)
    {
        return new SKColor(
            (byte)random.Next(30, 256),
            (byte)random.Next(30, 256),
            (byte)random.Next(30, 256),
            alpha);
    }
}
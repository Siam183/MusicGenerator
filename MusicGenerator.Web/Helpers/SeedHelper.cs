namespace MusicGenerator.Web.Helpers;

public static class SeedHelper
{
    public static int Combine(long seed, int page)
    {
        unchecked
        {
            return (int)(seed * 397 ^ page);
        }
    }
}
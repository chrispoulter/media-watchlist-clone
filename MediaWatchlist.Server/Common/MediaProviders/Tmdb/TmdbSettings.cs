namespace MediaWatchlist.Server.Common.MediaProviders.Tmdb;

public class TmdbSettings
{
    public static string SectionName { get; } = "Tmdb";

    public Uri ApiUrl { get; set; } = new("https://api.themoviedb.org/3/");

    public Uri ImageUrl { get; set; } = new("https://image.tmdb.org/t/p/w300/");

    public string ApiReadToken { get; set; } = null!;
}

using System.Collections.Generic;
using Jellyfin.Plugin.Kinopoisk.Common;
using Jellyfin.Plugin.Kinopoisk.Extensions;
using MediaBrowser.Model.Entities;
using MediaBrowser.Model.Providers;

namespace Jellyfin.Plugin.Kinopoisk.Api.Models;

/// <summary>
/// A series episode, from <c>TvSeriesEpisodes</c>, <c>SerialStructureSeason</c> or the episodes page of the site
/// (which has no id: <see cref="BaseMetadata.Id"/> stays 0).
/// </summary>
public sealed record FilmEpisode : BaseMetadata
{
    /// <summary>Gets the episode number within the season.</summary>
    public int Number { get; init; }

    /// <summary>Gets the season.</summary>
    public FilmSeason? Season { get; init; }

    /// <summary>Gets the title.</summary>
    public FilmTitle? Title { get; init; }

    /// <summary>Gets the release date.</summary>
    public FilmIncompleteDate? ReleaseDate { get; init; }

    /// <summary>Gets the synopsis.</summary>
    public string? Synopsis { get; init; }

    /// <summary>Gets the cover.</summary>
    public Image? Cover { get; init; }

    /// <summary>
    /// Builds the path of an episode's page on the site.
    /// </summary>
    /// <param name="seriesId">The Kinopoisk id of the series.</param>
    /// <param name="season">The season number.</param>
    /// <param name="number">The episode number within the season.</param>
    /// <returns>The path, e.g. <c>series/464963/season-8/episode-6</c>.</returns>
    public static string ToPagePath(int seriesId, int season, int number) => $"series/{seriesId}/season-{season}/episode-{number}";

    /// <summary>
    /// Gets the path of this episode's page on the site, by Kinopoisk's own numbering.
    /// </summary>
    /// <param name="seriesId">The Kinopoisk id of the series.</param>
    /// <returns>The path, or null when Kinopoisk gave no season or episode number.</returns>
    public string? GetPagePath(int seriesId) => Season is null || Number <= 0 ? null : ToPagePath(seriesId, Season.Number, Number);

    /// <inheritdoc />
    public override RemoteSearchResult ToSearchResult()
    {
        var result = new RemoteSearchResult
        {
            Name = Title?.Display,
            IndexNumber = Number,
            ParentIndexNumber = Season?.Number,
            Overview = Synopsis,
            ImageUrl = Cover?.Url,
            SearchProviderName = Constants.ProviderName,
        };
        result.SetKinopoiskId(Id);
        return result;
    }

    /// <inheritdoc />
    public override IEnumerable<(ImageType Type, string? Url)> GetArtwork()
    {
        yield return (ImageType.Primary, Cover?.Url);
    }
}

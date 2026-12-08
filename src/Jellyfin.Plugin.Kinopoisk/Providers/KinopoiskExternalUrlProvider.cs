using System.Collections.Generic;
using Jellyfin.Plugin.Kinopoisk.Api.Models;
using Jellyfin.Plugin.Kinopoisk.Common;
using Jellyfin.Plugin.Kinopoisk.Extensions;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Entities.Movies;
using MediaBrowser.Controller.Entities.TV;
using MediaBrowser.Controller.Providers;

namespace Jellyfin.Plugin.Kinopoisk.Providers;

/// <summary>
/// Adds the kinopoisk.ru link to movies, series, episodes and persons.
/// </summary>
public sealed class KinopoiskExternalUrlProvider : IExternalUrlProvider
{
    /// <inheritdoc />
    public string Name => Constants.PluginName;

    /// <inheritdoc />
    public IEnumerable<string> GetExternalUrls(BaseItem item)
    {
        var path = item is Episode episode ? GetEpisodePath(episode) : GetPath(item);
        if (path is not null)
        {
            yield return $"{Constants.SiteUrl}/{path}/";
        }
    }

    private static string? GetPath(BaseItem item)
    {
        var section = item switch
        {
            Movie => "film",
            Series => "series",
            Person => "name",
            _ => null,
        };

        return section is not null && item.TryGetKinopoiskId(out var kinopoiskId) ? $"{section}/{kinopoiskId}" : null;
    }

    // The path stored at the last refresh has Kinopoisk's own numbering. An episode refreshed before paths were
    // stored is linked by the library's numbers, which is wrong only for a series numbered differently from Kinopoisk.
    private static string? GetEpisodePath(Episode episode)
    {
        if (episode.TryGetEpisodePath(out var storedPath))
        {
            return storedPath;
        }

        return episode.Series is { } series
            && series.TryGetKinopoiskId(out var seriesId)
            && episode.ParentIndexNumber is { } season
            && episode.IndexNumber is { } number
            ? FilmEpisode.ToPagePath(seriesId, season, number)
            : null;
    }
}

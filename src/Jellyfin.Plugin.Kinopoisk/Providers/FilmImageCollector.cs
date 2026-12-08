using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Jellyfin.Plugin.Kinopoisk.Api;
using Jellyfin.Plugin.Kinopoisk.Api.Models;
using MediaBrowser.Model.Entities;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.Kinopoisk.Providers;

/// <summary>
/// Collects artwork of a film or series from all Kinopoisk sources.
/// </summary>
internal sealed class FilmImageCollector
{
    /// <summary>
    /// Categories requested one by one. A fixed list, so a new enum member never silently adds requests.
    /// <c>PROMO</c> is left out: it repeats the posters.
    /// </summary>
    internal static readonly FilmImageType[] RequestedTypes =
    [
        FilmImageType.Poster,
        FilmImageType.Cover,
        FilmImageType.Still,
        FilmImageType.Wallpaper,
        FilmImageType.Screenshot,
        FilmImageType.FanArt,
    ];

    private readonly IKinopoiskClient _client;
    private readonly ILogger _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="FilmImageCollector"/> class.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="logger">The logger.</param>
    public FilmImageCollector(IKinopoiskClient client, ILogger logger)
    {
        _client = client;
        _logger = logger;
    }

    /// <summary>
    /// Collects images: the base info gallery, the streaming page (if any) and every typed image category.
    /// The gallery is already in hand; the page and the categories are extras, so a failing one is logged
    /// and the artwork of the other sources is kept.
    /// </summary>
    /// <param name="baseInfo">The film or series base info.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Image pairs, best first.</returns>
    public async Task<IEnumerable<(ImageType Type, string? Url)>> CollectAsync(FilmInfo baseInfo, CancellationToken cancellationToken)
    {
        var streaming = new List<(ImageType Type, string? Url)>();
        var typed = new List<(ImageType Type, string? Url)>();
        try
        {
            if (!string.IsNullOrWhiteSpace(baseInfo.ContentId))
            {
                var contentId = baseInfo.ContentId;
                streaming.AddRange(await FetchExtraAsync(
                    async () => (await _client.GetFilmPageAsync(contentId, cancellationToken).ConfigureAwait(false)).GetArtwork(),
                    $"the streaming page artwork of {baseInfo.Id}").ConfigureAwait(false));
            }

            foreach (var type in RequestedTypes)
            {
                typed.AddRange(await FetchExtraAsync(
                    async () => ToArtwork(await _client.GetImagesAsync(baseInfo.Id, type, cancellationToken).ConfigureAwait(false)),
                    $"the {type} images of {baseInfo.Id}").ConfigureAwait(false));
            }
        }
        catch (KinopoiskApiException ex) when (ex.Kind == KinopoiskErrorKind.Transient)
        {
            // Kinopoisk is down even after the retries: asking for the remaining extras would only multiply the wait.
            LookupFailure.Log(_logger, ex, $"the remaining artwork of {baseInfo.Id}");
        }

        return [.. streaming, .. baseInfo.GetArtwork(), .. typed];
    }

    /// <summary>
    /// Converts typed images, skipping categories the plugin does not know.
    /// </summary>
    /// <param name="images">The images.</param>
    /// <returns>Image pairs.</returns>
    internal static IEnumerable<(ImageType Type, string? Url)> ToArtwork(FilmImages images)
        => from item in images.Items ?? []
           let category = item.Category
           where category is not null
           select (FilmInfo.ToImageType(category.Value), item.Image?.Url);

    /// <summary>
    /// Fetches one extra source; a source Kinopoisk has no entry for, or answers unexpectedly, yields nothing.
    /// An unavailable Kinopoisk still throws, so the caller stops asking.
    /// </summary>
    private async Task<IEnumerable<(ImageType Type, string? Url)>> FetchExtraAsync(
        Func<Task<IEnumerable<(ImageType Type, string? Url)>>> fetchAsync, string subject)
    {
        try
        {
            return await fetchAsync().ConfigureAwait(false);
        }
        catch (KinopoiskApiException ex) when (ex.Kind != KinopoiskErrorKind.Transient)
        {
            LookupFailure.Log(_logger, ex, subject);
            return [];
        }
    }
}

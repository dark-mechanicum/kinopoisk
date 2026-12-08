namespace Jellyfin.Plugin.Kinopoisk.Common;

/// <summary>
/// Plugin-wide constants.
/// </summary>
public static class Constants
{
    /// <summary>
    /// The plugin GUID.
    /// </summary>
    public const string PluginGuid = "9b3b77c3-61a9-43a0-bfea-0be2c473e8bd";

    /// <summary>
    /// The plugin display name.
    /// </summary>
    public const string PluginName = "КиноПоиск";

    /// <summary>
    /// The plugin description.
    /// </summary>
    public const string PluginDescription = "Информация о фильмах, сериалах и персонах с КиноПоиска";

    /// <summary>
    /// The provider name used for metadata and image providers.
    /// </summary>
    public const string ProviderName = PluginName;

    /// <summary>
    /// The provider id key holding the numeric Kinopoisk id.
    /// </summary>
    public const string KinopoiskIdKey = "kinopoisk";

    /// <summary>
    /// The provider id key holding the Kinopoisk content UUID.
    /// </summary>
    public const string ContentIdKey = "kinopoisk-content";

    /// <summary>
    /// The provider id key holding the path of an episode's page on the site,
    /// e.g. <c>series/464963/season-8/episode-6</c>.
    /// </summary>
    public const string EpisodePathKey = "kinopoisk-episode";

    /// <summary>
    /// The language of fetched metadata.
    /// </summary>
    public const string MetadataLanguage = "ru";

    /// <summary>
    /// The public Kinopoisk site.
    /// </summary>
    public const string SiteUrl = "https://www.kinopoisk.ru";

    /// <summary>
    /// Yandex city id sent with search suggestions: Moscow, as the kinopoisk.ru web client sends.
    /// Without it Kinopoisk intermittently answers with no suggestions at all.
    /// </summary>
    public const int YandexCityId = 213;

    /// <summary>
    /// The tag given to titles in the Kinopoisk Top-250 of films or of series.
    /// </summary>
    public const string Top250Tag = "Топ-250 КиноПоиска";

    /// <summary>
    /// The number of Kinopoisk facts that make up a person's overview; the full list can run to dozens.
    /// </summary>
    public const int PersonBiographyFacts = 10;
}

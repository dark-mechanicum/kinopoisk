namespace Jellyfin.Plugin.Kinopoisk.Tests;

/// <summary>
/// Long-lived Kinopoisk entries the live tests rely on. If one of them changes on Kinopoisk itself,
/// update it here; anything else failing means the API changed.
/// </summary>
public static class KnownTitles
{
    /// <summary>«Матрица» / The Matrix (1999).</summary>
    public const int MatrixId = 301;

    /// <summary>Content UUID of «Матрица» on the streaming service.</summary>
    public const string MatrixContentId = "4824a95e60a7db7e86f14137516ba590";

    /// <summary>«Игра престолов» / Game of Thrones (2011-2019).</summary>
    public const int GameOfThronesId = 464963;

    /// <summary>«Метод» (2015), a series available on the streaming service with season content ids.</summary>
    public const int MetodId = 838050;

    /// <summary>Content UUID of «Метод».</summary>
    public const string MetodContentId = "49635d28e64c834f8c7327ebd9e421a2";

    /// <summary>Content UUID of season 1 of «Метод» (16 episodes).</summary>
    public const string MetodSeason1ContentId = "406547c4784c613a96dadc9321e78afa";

    /// <summary>«Незнайка на Луне» (1997-1999): a cartoon Kinopoisk files as a TV series, often kept as a movie.</summary>
    public const int NeznaykaNaLuneId = 41562;

    /// <summary>«Незнайка на Луне 2» (1999), the film sequel of «Незнайка на Луне».</summary>
    public const int NeznaykaNaLune2Id = 41563;

    /// <summary>«Незнайка учится» (1961).</summary>
    public const int NeznaykaUchitsyaId = 257947;

    /// <summary>Keanu Reeves.</summary>
    public const int KeanuReevesId = 7836;

    /// <summary>Lana Wachowski.</summary>
    public const int LanaWachowskiId = 23330;

    /// <summary>An id no film, series or person has.</summary>
    public const int UnknownId = 999_999_999;

    /// <summary>Bill Pope, cinematographer of «Матрица».</summary>
    public const int BillPopeId = 278101;

    /// <summary>Холли Барио: Kinopoisk has no photo and returns a placeholder SVG.</summary>
    public const int PhotolessPersonId = 544474;

    /// <summary>«Чернобыль» / Chernobyl (2019), a miniseries: one run, 59-minute episodes, in the series Top-250.</summary>
    public const int ChernobylId = 1227803;

    /// <summary>«Симпсоны» / The Simpsons (1989-): still on air, 22-minute episodes, not in the Top-250.</summary>
    public const int SimpsonsId = 77164;

    /// <summary>Heath Ledger (1979-2008).</summary>
    public const int HeathLedgerId = 1183;

    /// <summary>Episode id of «Железный Трон» / The Iron Throne, the «Игра престолов» finale (S8E6).</summary>
    public const int GameOfThronesFinaleId = 2046954;

    /// <summary>Episode id of «Зима близко» / Winter Is Coming, the «Игра престолов» pilot (S1E1).</summary>
    public const int GameOfThronesPilotId = 2046875;

    /// <summary>«Монолог фармацевта» / The Apothecary Diaries (2023-): 3 seasons of 24, season 3 still announced.</summary>
    public const int ApothecaryDiariesId = 5258557;

    /// <summary>Episode id of «Монолог фармацевта» S3E3, an announced episode.</summary>
    public const int ApothecaryDiariesS3E3Id = 14262890;

    /// <summary>Number of «Симпсоны» episodes the episodes page of the site listed in October 2026; it only grows.</summary>
    public const int SimpsonsEpisodesListed = 769;

    /// <summary>«Игра престолов» episode count by season on the episodes page of the site.</summary>
    public static readonly int[] GameOfThronesSeasonLengths = [10, 10, 10, 10, 10, 10, 7, 6];
}

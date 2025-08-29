using System;
using System.Collections.Generic;

namespace WatchListApi.Models;

public partial class AnimeList
{
    public int WatchListId { get; set; }

    public int UserId { get; set; }

    public int? AnimeId { get; set; }

    public string Status { get; set; } = null!;

    public virtual Anime Anime { get; set; } = null!;

    public virtual WatchListUser User { get; set; } = null!;
}

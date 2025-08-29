using System;
using System.Collections.Generic;

namespace WatchListApi.Models;

public partial class AnimeListDTO
{
    public int WatchListId { get; set; }

    public int UserId { get; set; }

    public int? AnimeId { get; set; }

    public string Status { get; set; } = null!;

    public virtual AnimeDTO Anime { get; set; } = null!;

    public virtual WatchListUserDTO User { get; set; } = null!;
}

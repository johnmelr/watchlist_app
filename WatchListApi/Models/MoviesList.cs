using System;
using System.Collections.Generic;

namespace WatchListApi.Models;

public partial class MoviesList
{
    public int MoviesListId { get; set; }

    public int UserId { get; set; }

    public int MovieId { get; set; }

    public string Status { get; set; } = null!;

    public virtual Movie Movie { get; set; } = null!;

    public virtual WatchListUser User { get; set; } = null!;
}

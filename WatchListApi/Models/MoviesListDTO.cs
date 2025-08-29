using System;
using System.Collections.Generic;

namespace WatchListApi.Models;

public partial class MoviesListDTO
{
    public int MoviesListId { get; set; }

    public int UserId { get; set; }

    public int MovieId { get; set; }

    public string Status { get; set; } = null!;

    public virtual MovieDTO Movie { get; set; } = null!;

    public virtual WatchListUserDTO User { get; set; } = null!;
}

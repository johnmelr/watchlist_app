using System;
using System.Collections.Generic;

namespace WatchListApi.Models;

public partial class WatchListUser
{
    public int UserId { get; set; }

    public string Username { get; set; } = null!;

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public virtual ICollection<AnimeList> AnimeLists { get; set; } = new List<AnimeList>();

    public virtual ICollection<MoviesList> MoviesLists { get; set; } = new List<MoviesList>();
}

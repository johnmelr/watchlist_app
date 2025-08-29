using System;
using System.Collections.Generic;

namespace WatchListApi.Models;

public partial class Movie
{
    public int MovieId { get; set; }

    public string Title { get; set; } = null!;

    public int? ReleaseYear { get; set; }

    public string? Director { get; set; }

    public decimal? Rating { get; set; }

    public int? DurationMinutes { get; set; }

    public string? Language { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<MoviesList> MoviesLists { get; set; } = new List<MoviesList>();

    public virtual ICollection<Genre> Genres { get; set; } = new List<Genre>();
}

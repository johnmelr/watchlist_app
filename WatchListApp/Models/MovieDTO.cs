using System;
using System.Collections.Generic;

namespace WatchListApp.Models;

public partial class MovieDTO
{
    public int MovieId { get; set; }

    public string Title { get; set; } = null!;

    public int? ReleaseYear { get; set; }

    public string? Director { get; set; }

    public decimal? Rating { get; set; }

    public int? DurationMinutes { get; set; }

    public string? Language { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<GenreDTO> Genres { get; set; } = new List<GenreDTO>();
}

using System;
using System.Collections.Generic;

namespace WatchListApi.Models;

public partial class Genre
{
    public int GenreId { get; set; }

    public string GenreName { get; set; } = null!;

    public virtual ICollection<Anime> Animes { get; set; } = new List<Anime>();

    public virtual ICollection<Movie> Movies { get; set; } = new List<Movie>();
}

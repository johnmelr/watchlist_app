using System;
using System.Collections.Generic;

namespace WatchListApp.Models;

public partial class WatchListUserDTO
{
    public int UserId { get; set; }

    public string Username { get; set; } = null!;

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public virtual ICollection<AnimeListDTO> AnimeLists { get; set; } = new List<AnimeListDTO>();

    public virtual ICollection<MoviesListDTO> MoviesLists { get; set; } = new List<MoviesListDTO>();
}

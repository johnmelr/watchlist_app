using System;
using System.Collections.Generic;

namespace WatchListApi.Models;

public partial class GenreDTO
{
    public int GenreId { get; set; }

    public string GenreName { get; set; } = null!;
}

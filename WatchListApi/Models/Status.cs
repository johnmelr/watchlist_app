using System;
using System.Collections.Generic;

namespace WatchListApi.Models;

public partial class Status
{
    public int StatusId { get; set; }

    public string StatusName { get; set; } = null!;
}

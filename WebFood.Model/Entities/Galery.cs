using System;
using System.Collections.Generic;

namespace WebFood.Model.Entities;

public partial class Galery
{
    public int Id { get; set; }

    public string? Thumbnail { get; set; }

    public int? ProductId { get; set; }

    public virtual Product? Product { get; set; }
}

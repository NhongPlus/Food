using System;
using System.Collections.Generic;

namespace WebFood.Model.Entities;

public partial class Ingredient
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Quantity { get; set; }

    public string? Unit { get; set; }
}

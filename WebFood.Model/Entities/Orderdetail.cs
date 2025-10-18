using System;
using System.Collections.Generic;

namespace WebFood.Model.Entities;

public partial class Orderdetail
{
    public int Id { get; set; }

    public double? Price { get; set; }

    public int? Quantity { get; set; }

    public double? Total { get; set; }

    public int? ProductId { get; set; }

    public int? OrderId { get; set; }

    public int? Status { get; set; }

    public virtual Order? Order { get; set; }

    public virtual Product? Product { get; set; }
}

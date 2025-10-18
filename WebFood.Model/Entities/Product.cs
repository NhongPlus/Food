using System;
using System.Collections.Generic;

namespace WebFood.Model.Entities;

public partial class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public double Price { get; set; }

    public double? Discount { get; set; }

    public int? Quantity { get; set; }

    public string? Thumbnail { get; set; }

    public string? Description { get; set; }

    public byte? IsFeatured { get; set; }

    public int? Status { get; set; }

    public int? CategoryId { get; set; }

    public DateTime? CreateAt { get; set; }

    public DateTime? UpdateAt { get; set; }

    public int? Star { get; set; }

    public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

    public virtual Category? Category { get; set; }

    public virtual ICollection<Galery> Galeries { get; set; } = new List<Galery>();

    public virtual ICollection<Orderdetail> Orderdetails { get; set; } = new List<Orderdetail>();
}

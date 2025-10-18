using System;
using System.Collections.Generic;

namespace WebFood.Model.Entities;

public partial class Order
{
    public int Id { get; set; }

    public string? Fullname { get; set; }

    public string? Email { get; set; }

    public string? Phonenumber { get; set; }

    public string? Address { get; set; }

    public string? Note { get; set; }

    public DateTime? Orderdate { get; set; }

    public int? Status { get; set; }

    public double? Total { get; set; }

    public int? UserId { get; set; }

    public virtual ICollection<Orderdetail> Orderdetails { get; set; } = new List<Orderdetail>();

    public virtual User? User { get; set; }
}

using WebFood.Model.Entities;

namespace WebFood.ViewModels
{
    public class CartItem
    {
        public int Id { get; set; }

        public int? CartId { get; set; }

        public int? ProductId { get; set; }

        public int Quantity { get; set; }

        public double Price { get; set; }

        public double? Total { get; set; }

    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebFood.Model.Entities;
using System.Linq;
using System.Threading.Tasks;

namespace WebFood.Controllers
{
    public class CartController : Controller
    {
        private readonly ShopFoodContext db;

        public CartController(ShopFoodContext context)
        {
            db = context;
        }

        public async Task<IActionResult> Index()
        {
            var cartItems = await db.CartItems.Include(c => c.Product).ToListAsync();
            return View(cartItems);
        }

        public async Task<IActionResult> AddToCart(int id, int quantity = 1)
        {
            var item = await db.CartItems.SingleOrDefaultAsync(x => x.ProductId == id);

            if (item == null)
            {
                var product = await db.Products.SingleOrDefaultAsync(x => x.Id == id);
                if (product != null)
                {
                    db.CartItems.Add(new CartItem { ProductId = id, Quantity = quantity });
                }
            }
            else
            {
                item.Quantity += quantity;
            }

            await db.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int id, int quantity)
        {
            var item = await db.CartItems.SingleOrDefaultAsync(x => x.ProductId == id);
            if (item != null)
            {
                if (quantity > 0)
                {
                    item.Quantity = quantity;
                }
                else
                {
                    db.CartItems.Remove(item);
                }
            }

            await db.SaveChangesAsync();
            var cartItems = await db.CartItems.Include(c => c.Product).ToListAsync();
            var total = cartItems.Sum(x => x.Product.Price * x.Quantity);
            return Json(new { success = true, total });
        }

        public async Task<IActionResult> RemoveFromCart(int id)
        {
            var item = await db.CartItems.SingleOrDefaultAsync(x => x.ProductId == id);
            if (item != null)
            {
                db.CartItems.Remove(item);
            }

            await db.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}

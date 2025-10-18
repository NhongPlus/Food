using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebFood.Model.Entities;
using WebFood.Repository;

namespace WebFood.Controllers
{
    public class ShopController : Controller
    {
        private readonly CategoryRepository _cateRepo;
        private readonly ProductRepository _proRepo;
        private readonly ILogger<ShopController> _logger;
        private readonly ShopFoodContext _foodContext;

        public ShopController(ILogger<ShopController> logger, ShopFoodContext foodContext, CategoryRepository cateRepo, ProductRepository proRepo)
        {
            _logger = logger;
            _foodContext = foodContext;
            _cateRepo = cateRepo;
            _proRepo = proRepo;
        }

        public IActionResult Index(int? loai, string searchTerm, int page = 1)
        {
            const int PageSize = 9;
            var products = _proRepo.GetAll().AsQueryable();

            if (loai.HasValue)
            {
                products = products.Where(p => p.CategoryId == loai.Value);
            }

            if (!string.IsNullOrEmpty(searchTerm))
            {
                products = products.Where(p => p.Name.Contains(searchTerm) || p.Description.Contains(searchTerm));
            }

            // Phân trang
            var totalItems = products.Count();
            var totalPages = (int)Math.Ceiling((double)totalItems / PageSize);
            var paginatedProducts = products.Skip((page - 1) * PageSize).Take(PageSize).ToList();

            var categories = _cateRepo.GetAll().ToList();

            var viewModel = new Tuple<List<Product>, List<Category>>(
                paginatedProducts,
                categories
            );

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            return View(viewModel);
        }


        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = _foodContext.Products
                .SingleOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return View("product-details", product);
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebFood.Model.Entities;
using WebFood.Models;
using WebFood.Repository;

namespace WebFood.Controllers
{
	public class HomeController : Controller
	{
		private readonly ILogger<HomeController> _logger;
		private readonly ProductRepository _productRepository;
		private readonly CategoryRepository _categoryRepository;
		private readonly FeedBackRepository _feed;

		public HomeController(ILogger<HomeController> logger)
		{
			_feed = new FeedBackRepository();
			_productRepository = new ProductRepository();
			_categoryRepository = new CategoryRepository();
			_logger = logger;
		}

		public IActionResult Index()
		{
			var newProduct = _productRepository.GetAll().OrderByDescending(p => p.UpdateAt).Take(10).ToList();
			var topProduct = _productRepository.GetAll().OrderByDescending(p => p.Discount).Take(6).ToList();
			var listProduct = _categoryRepository.GetAll().OrderByDescending(p => p.Name).ToList();
			var tupleModel = new Tuple<List<Product>, List<Product>, List<Category> >(newProduct, topProduct, listProduct);
			return View(tupleModel);
		}

		public IActionResult Privacy()
		{
			return View();
		}
		[Route("/404")]
		public IActionResult NotFound()
		{
			return View();
		}

		[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
		public IActionResult Error()
		{
			return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
		}
	}
}

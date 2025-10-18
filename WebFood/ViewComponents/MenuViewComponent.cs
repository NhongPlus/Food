using WebFood.Model.Entities;
using Microsoft.AspNetCore.Mvc;
using WebFood.ViewModels;

namespace WebFood.ViewComponents
{
    public class MenuViewComponent : ViewComponent
    {
        private readonly ShopFoodContext db;

        public MenuViewComponent(ShopFoodContext context) => db = context;

        public IViewComponentResult Invoke()
        {
            var data = db.Categories.Select(lo => new MenuVM
            {
                Id = lo.Id,
                Name = lo.Name,
            }).OrderBy(p => p.Name);

            return View(data); // Default.cshtml
                               //return View("Default", data);
        }
    }
}
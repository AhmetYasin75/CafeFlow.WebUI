using System.Diagnostics;
using CafeFlow.Business.Services;
using CafeFlow.WebUI.Models;
using Microsoft.AspNetCore.Mvc;

namespace CafeFlow.WebUI.Controllers
{
    public class HomeController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly IProductService _productService;

        // Dependency Injection: iki servisi de sistem verir.
        public HomeController(ICategoryService categoryService, IProductService productService)
        {
            _categoryService = categoryService;
            _productService = productService;
        }

        public async Task<IActionResult> Index()
        {
            // Ýki servisten veriyi alýp tek pakette View'a gönderiyoruz.
            var model = new HomeViewModel
            {
                Categories = await _categoryService.GetActiveAsync(),
                FeaturedProducts = await _productService.GetFeaturedAsync()
            };

            return View(model);
        }

        // Program.cs'teki "/Home/Error" yönlendirmesi bunu kullanýr; kalsýn.
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
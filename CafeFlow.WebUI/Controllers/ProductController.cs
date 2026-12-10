using CafeFlow.Business.Services;
using CafeFlow.WebUI.Models;
using Microsoft.AspNetCore.Mvc;

namespace CafeFlow.WebUI.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public ProductController(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        // Adres: /Product?categoryId=2&search=latte
        // Parametreler adresteki ?... kısmından otomatik gelir; yoksa null olur.
        public async Task<IActionResult> Index(int? categoryId, string? search)
        {
            var model = new MenuViewModel
            {
                Products = await _productService.GetMenuAsync(categoryId, search),
                Categories = await _categoryService.GetActiveAsync(),
                SelectedCategoryId = categoryId,
                Search = search
            };

            return View(model);
        }

        // Adres: /Product/Detail/5  (5 = ürünün Id'si)
        public async Task<IActionResult> Detail(int id)
        {
            // Ürünü kategorisi ve seçenekleriyle getir (az önce yazdığımız servis metodu).
            var product = await _productService.GetByIdAsync(id);

            // Ürün yoksa, pasifse ya da kategorisi pasifse: 404 (bulunamadı).
            // Müşteri adresi elle değiştirip gizli bir ürünü açamaz.
            if (product == null)
                return NotFound();

            return View(product);
        }
    }
}
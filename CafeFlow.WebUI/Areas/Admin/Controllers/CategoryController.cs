using CafeFlow.Business.Services;
using Microsoft.AspNetCore.Mvc;
using CafeFlow.Entity.Entities;
using CafeFlow.WebUI.Models;

namespace CafeFlow.WebUI.Areas.Admin.Controllers
{
    // [Area("Admin")]: bu controller Admin area'sına ait.
    // Bu etiket olmazsa /Admin/Category adresi bulunamaz.
    [Area("Admin")]
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;

        // Dependency Injection: servisi Program.cs'teki kayıt sayesinde sistem verir.
        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // Adres: /Admin/Category (Index varsayılan action'dır)
        public async Task<IActionResult> Index()
        {
            // Tüm kategorileri (pasifler dahil) servisten al.
            var categories = await _categoryService.GetAllAsync();

            // View(categories): listeyi ekrana (Index.cshtml) gönderir.
            return View(categories);

            return View(categories);
        }   // <-- Index burada kapanıyor (eksik olan buydu)

        // GET: /Admin/Category/Create -> boş formu gösterir.
        public IActionResult Create()
        {
            return View(new CategoryFormViewModel());
        }

        // POST: /Admin/Category/Create -> form gönderilince çalışır.
        // [HttpPost]: bu metot sadece POST isteğinde çalışır.
        // [ValidateAntiForgeryToken]: formun başka siteden sahte gönderilmesini engeller (CSRF koruması).
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryFormViewModel model)
        {
            // ModelState.IsValid: ViewModel'deki kurallar ([Required] vb.) sağlandı mı?
            // Sağlanmadıysa formu, girilen değerlerle ve hata mesajlarıyla tekrar göster.
            if (!ModelState.IsValid)
                return View(model);

            // ViewModel -> Entity: formdaki veriyi veritabanı sınıfına aktarıyoruz.
            var category = new Category
            {
                Name = model.Name.Trim(),   // Trim: baştaki/sondaki boşlukları siler
                DisplayOrder = model.DisplayOrder,
                IsActive = model.IsActive
            };

            await _categoryService.CreateAsync(category);

            // TempData: bir sonraki sayfaya tek seferlik mesaj taşır.
            TempData["Success"] = "Kategori başarıyla eklendi.";

            // Redirect: listeye yönlendir (sayfa yenilenince form tekrar gönderilmesin).
            return RedirectToAction(nameof(Index));
        }

        // GET: /Admin/Category/Edit/3 -> formu mevcut değerlerle doldurup gösterir.
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);

            // Adresteki id'ye ait kategori yoksa 404 (bulunamadı) döndür.
            if (category == null)
                return NotFound();

            // Entity -> ViewModel: veritabanı verisini forma taşıyoruz.
            var model = new CategoryFormViewModel
            {
                Id = category.Id,
                Name = category.Name,
                DisplayOrder = category.DisplayOrder,
                IsActive = category.IsActive
            };

            // Create ile aynı formu kullanıyoruz; "Edit" adlı View'a gönderilir.
            return View(model);
        }

        // POST: /Admin/Category/Edit -> değişiklikleri kaydeder.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CategoryFormViewModel model)
        {
            // Kurallar sağlanmadıysa formu hatalarla tekrar göster.
            if (!ModelState.IsValid)
                return View(model);

            // Güncellenecek kaydı veritabanından yeniden çekiyoruz.
            // Böylece formda olmayan alanlar (CreatedDate gibi) korunur.
            var category = await _categoryService.GetByIdAsync(model.Id);
            if (category == null)
                return NotFound();

            // Sadece formdaki alanları güncelliyoruz.
            category.Name = model.Name.Trim();
            category.DisplayOrder = model.DisplayOrder;
            category.IsActive = model.IsActive;

            await _categoryService.UpdateAsync(category);

            TempData["Success"] = "Kategori güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Admin/Category/Delete -> kategoriyi siler.
        // Silme verisi değiştirdiği için sadece POST ile çalışır (link ile silinemez).
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            // Servis iki değer döndürür: işlem başarılı mı + kullanıcıya gösterilecek mesaj.
            // (bool, string) tuple'ını iki ayrı değişkene açıyoruz.
            var (success, message) = await _categoryService.DeleteAsync(id);

            // Başarılıysa yeşil, değilse kırmızı mesaj göstereceğiz.
            if (success)
                TempData["Success"] = message;
            else
                TempData["Error"] = message;

            return RedirectToAction(nameof(Index));
        }
    }   // <-- sınıf kapanışı
}       // <-- namespace kapanışı
using CafeFlow.Business.Patterns.Decorator;
using CafeFlow.Business.Patterns.Strategy;
using CafeFlow.Business.Services;
using CafeFlow.Entity.Enums;
using CafeFlow.WebUI.Helpers;
using CafeFlow.WebUI.Models;
using Microsoft.AspNetCore.Mvc;

namespace CafeFlow.WebUI.Controllers
{
    public class CartController : Controller
    {
        // Sepetin ve seçilen sipariş türünün oturumdaki (Session) anahtarları
        private const string CartKey = "Cart";
        private const string OrderTypeKey = "OrderType";

        private readonly IProductService _productService;

        public CartController(IProductService productService)
        {
            _productService = productService;
        }

        // Ürün detay formu buraya POST eder: /Cart/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(
            int productId, int quantity,
            int? sizeId, int? milkId, int? shotId, int? syrupId)
        {
            // 1) Ürün var mı, aktif mi? (servis pasif ürünü null döndürür)
            var product = await _productService.GetByIdAsync(productId);
            if (product == null)
                return NotFound();

            // 2) Adet kontrolü: istemciye güvenme, sunucuda tekrar bak
            if (quantity < 1 || quantity > 20)
            {
                TempData["Error"] = "Adet 1 ile 20 arasında olmalı.";
                return RedirectToAction("Detail", "Product", new { id = productId });
            }

            // 3) Seçenek Id'leri bu ürüne ait, aktif ve doğru türde mi?
            // Boş (null) olabilir: seçenek seçilmemiş demektir, sorun değil.
            bool Gecerli(int? optionId, OptionType tur) =>
                optionId == null ||
                product.Options.Any(o => o.Id == optionId && o.IsActive && o.OptionType == tur);

            if (!Gecerli(sizeId, OptionType.Size) ||
                !Gecerli(milkId, OptionType.Milk) ||
                !Gecerli(shotId, OptionType.Shot) ||
                !Gecerli(syrupId, OptionType.Syrup))
            {
                TempData["Error"] = "Geçersiz seçenek gönderildi.";
                return RedirectToAction("Detail", "Product", new { id = productId });
            }

            // 4) Sepeti oturumdan oku (yoksa boş liste başlat)
            var cart = HttpContext.Session.GetObject<List<CartItem>>(CartKey) ?? new List<CartItem>();

            // Aynı ürün + aynı seçenekler zaten sepette mi?
            var mevcut = cart.FirstOrDefault(i =>
                i.ProductId == productId &&
                i.SizeId == sizeId && i.MilkId == milkId &&
                i.ShotId == shotId && i.SyrupId == syrupId);

            if (mevcut != null)
            {
                // Aynıysa yeni satır açma, adedi artır (en fazla 20)
                mevcut.Quantity = Math.Min(20, mevcut.Quantity + quantity);
            }
            else
            {
                // Farklı özelleştirme = ayrı satır (case şartı)
                cart.Add(new CartItem
                {
                    ProductId = productId,
                    Quantity = quantity,
                    SizeId = sizeId,
                    MilkId = milkId,
                    ShotId = shotId,
                    SyrupId = syrupId
                });
            }

            // 5) Sepeti oturuma geri yaz
            HttpContext.Session.SetObject(CartKey, cart);

            // PRG (Post-Redirect-Get): sayfa yenilenince form tekrar gönderilmesin.
            TempData["Success"] = $"{product.Name} sepete eklendi.";
            return RedirectToAction("Detail", "Product", new { id = productId });
        }

        // Adres: /Cart
        public async Task<IActionResult> Index()
        {
            var cart = HttpContext.Session.GetObject<List<CartItem>>(CartKey) ?? new List<CartItem>();

            var model = new CartViewModel();
            var gecerliSatirlar = new List<CartItem>();

            foreach (var item in cart)
            {
                var product = await _productService.GetByIdAsync(item.ProductId);

                // Ürün pasife alınmış ya da silinmişse satırı sepetten düşür
                if (product == null)
                    continue;

                // Fiyatı sunucuda hesapla: Decorator zinciri (temel + boyut + süt + shot + şurup)
                var price = ProductPriceCalculator.Build(
                    product, item.SizeId, item.MilkId, item.ShotId, item.SyrupId);

                model.Lines.Add(new CartLineViewModel
                {
                    LineId = item.LineId,
                    ProductId = product.Id,
                    ProductName = product.Name,
                    ImageUrl = product.ImageUrl,
                    Description = price.GetDescription(),
                    UnitPrice = price.GetPrice(),
                    Quantity = item.Quantity
                });

                gecerliSatirlar.Add(item);
            }

            // Düşen satır olduysa temizlenmiş sepeti oturuma geri yaz
            if (gecerliSatirlar.Count != cart.Count)
                HttpContext.Session.SetObject(CartKey, gecerliSatirlar);

            // Müşteri sipariş türü seçtiyse oturumdan oku
            var secili = HttpContext.Session.GetInt32(OrderTypeKey);
            if (secili != null && Enum.IsDefined(typeof(OrderType), secili.Value))
            {
                model.SelectedOrderType = (OrderType)secili.Value;

                // STRATEGY deseni: sipariş türüne göre doğru ücret kuralı seçilir ve çalışır.
                // Controller hangi kuralın çalıştığını bilmez; sadece "ücreti hesapla" der.
                if (!model.IsEmpty)
                {
                    var strategy = FeeStrategySelector.Select(model.SelectedOrderType.Value);
                    model.DeliveryFee = strategy.CalculateFee(model.Subtotal);
                }
            }

            return View(model);
        }

        // Adres: /Cart/UpdateQuantity (sepet sayfasındaki + / - düğmeleri buraya POST eder)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateQuantity(Guid lineId, int quantity)
        {
            var cart = HttpContext.Session.GetObject<List<CartItem>>(CartKey) ?? new List<CartItem>();

            var line = cart.FirstOrDefault(i => i.LineId == lineId);
            if (line != null)
            {
                if (quantity < 1)
                {
                    // Adet 1'in altına inerse satırı sepetten çıkar
                    cart.Remove(line);
                }
                else
                {
                    // Üst sınır sunucuda uygulanır: en fazla 20
                    line.Quantity = Math.Min(20, quantity);
                }

                HttpContext.Session.SetObject(CartKey, cart);
            }

            // PRG: sayfa yenilenince işlem tekrar edilmesin
            return RedirectToAction(nameof(Index));
        }

        // Adres: /Cart/Remove (sepet sayfasındaki "Sil" düğmesi buraya POST eder)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(Guid lineId)
        {
            var cart = HttpContext.Session.GetObject<List<CartItem>>(CartKey) ?? new List<CartItem>();

            // Listeden bu satırı çıkar (yoksa hiçbir şey olmaz)
            cart.RemoveAll(i => i.LineId == lineId);

            HttpContext.Session.SetObject(CartKey, cart);
            TempData["Success"] = "Ürün sepetten çıkarıldı.";
            return RedirectToAction(nameof(Index));
        }

        // Adres: /Cart/SetOrderType (sipariş türü kartları buraya POST eder)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SetOrderType(OrderType orderType)
        {
            // İstemciden gelen değer geçerli bir sipariş türü mü? (elle uydurulmuş sayıya karşı)
            if (!Enum.IsDefined(typeof(OrderType), orderType))
            {
                TempData["Error"] = "Geçersiz sipariş türü.";
                return RedirectToAction(nameof(Index));
            }

            // Enum'u sayı olarak oturuma yaz
            HttpContext.Session.SetInt32(OrderTypeKey, (int)orderType);
            return RedirectToAction(nameof(Index));
        }
    }
}
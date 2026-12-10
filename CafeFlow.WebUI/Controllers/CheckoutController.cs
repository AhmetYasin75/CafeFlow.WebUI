using CafeFlow.Business.Models;
using CafeFlow.Business.Services;
using CafeFlow.Entity.Enums;
using CafeFlow.WebUI.Helpers;
using CafeFlow.WebUI.Models;
using Microsoft.AspNetCore.Mvc;

namespace CafeFlow.WebUI.Controllers
{
    public class CheckoutController : Controller
    {
        // Oturum (Session) anahtarları: CartController ile aynı olmalı
        private const string CartKey = "Cart";
        private const string OrderTypeKey = "OrderType";

        // QR bağlantısı açıldığında masa kodu bu anahtarla oturuma yazılacak (sonraki adım)
        private const string QrTokenKey = "QrToken";

        private readonly IOrderService _orderService;

        public CheckoutController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // Adres: /Checkout  (sipariş formunu gösterir)
        [HttpGet]
        public IActionResult Index()
        {
            // Sepet boşsa ya da sipariş türü seçilmediyse sepete geri gönder
            var yonlendirme = SepetHazirMi(out var orderType);
            if (yonlendirme != null)
                return yonlendirme;

            // Sayfada "Teslimat siparişi" gibi bilgi göstermek için
            ViewData["OrderType"] = orderType;
            return View(new CheckoutViewModel());
        }

        // Adres: /Checkout  (form gönderilince çalışır)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(CheckoutViewModel model)
        {
            var yonlendirme = SepetHazirMi(out var orderType);
            if (yonlendirme != null)
                return yonlendirme;

            ViewData["OrderType"] = orderType;

            // Basit form kuralları (zorunlu alan, uzunluk, telefon biçimi) burada kontrol edilir
            if (!ModelState.IsValid)
                return View(model);

            // Oturumdaki sepeti Business katmanının anladığı "sipariş isteği"ne çeviriyoruz.
            // Fiyat gönderilmiyor: sunucu kendisi hesaplayacak.
            var cart = HttpContext.Session.GetObject<List<CartItem>>(CartKey)!;

            var request = new OrderRequest
            {
                OrderType = orderType,
                FullName = model.FullName,
                Phone = model.Phone,
                Email = model.Email,
                Address = model.Address,
                Note = model.Note,
                QrToken = HttpContext.Session.GetString(QrTokenKey),
                Lines = cart.Select(i => new OrderLineRequest
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    SizeId = i.SizeId,
                    MilkId = i.MilkId,
                    ShotId = i.ShotId,
                    SyrupId = i.SyrupId
                }).ToList()
            };

            // Doğrulama zinciri + sipariş üretimi + transaction burada çalışır
            var result = await _orderService.PlaceOrderAsync(request);

            if (!result.Success)
            {
                // Zincirin döndürdüğü Türkçe hata formun üstünde gösterilir
                ModelState.AddModelError(string.Empty, result.Error!);
                return View(model);
            }

            // Sipariş verildi: sepeti temizle
            HttpContext.Session.Remove(CartKey);

            // PRG: sayfa yenilenirse sipariş tekrar verilmesin
            TempData["OrderNumber"] = result.OrderNumber;
            return RedirectToAction(nameof(Success));
        }

        // Adres: /Checkout/Success  ("Siparişin alındı" sayfası)
        public IActionResult Success()
        {
            // Sipariş numarası yoksa (adres elle açıldıysa) ana sayfaya gönder
            var orderNumber = TempData["OrderNumber"] as string;
            if (orderNumber == null)
                return RedirectToAction("Index", "Home");

            ViewData["OrderNumber"] = orderNumber;
            return View();
        }

        // Sepet dolu mu ve sipariş türü seçilmiş mi? Değilse müşteriyi sepete yönlendirir.
        // Sorun yoksa null döner ve sipariş türünü orderType'a yazar.
        private IActionResult? SepetHazirMi(out OrderType orderType)
        {
            orderType = default;

            var cart = HttpContext.Session.GetObject<List<CartItem>>(CartKey);
            if (cart == null || cart.Count == 0)
            {
                TempData["Error"] = "Sepetin boş, önce ürün eklemelisin.";
                return RedirectToAction("Index", "Cart");
            }

            var secili = HttpContext.Session.GetInt32(OrderTypeKey);
            if (secili == null || !Enum.IsDefined(typeof(OrderType), secili.Value))
            {
                TempData["Error"] = "Önce siparişini nasıl almak istediğini seç.";
                return RedirectToAction("Index", "Cart");
            }

            orderType = (OrderType)secili.Value;
            return null;
        }
    }
}
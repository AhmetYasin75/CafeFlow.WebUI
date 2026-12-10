using CafeFlow.Business.Services;
using CafeFlow.Entity.Enums;
using Microsoft.AspNetCore.Mvc;

namespace CafeFlow.WebUI.Controllers
{
    // Masadaki QR kodun açtığı adresi karşılar: /qr/CF-T01-ROSE
    public class QrController : Controller
    {
        // CheckoutController ve CartController ile aynı oturum anahtarları
        private const string OrderTypeKey = "OrderType";
        private const string QrTokenKey = "QrToken";

        private readonly ITableService _tableService;

        public QrController(ITableService tableService)
        {
            _tableService = tableService;
        }

        // Özel rota: normal rota "/qr/xyz" içindeki xyz'yi action adı sayardı,
        // biz onu token olarak almak istiyoruz.
        [HttpGet("qr/{token}")]
        public async Task<IActionResult> Index(string token)
        {
            // QR doğrulama: token veritabanındaki aktif bir masayla eşleşmeli
            var table = await _tableService.GetActiveByQrTokenAsync(token);

            if (table == null)
            {
                TempData["Error"] = "Bu QR kodu geçerli bir masayla eşleşmedi.";
                return RedirectToAction("Index", "Home");
            }

            // Masa kodunu ve sipariş türünü oturuma yaz: müşteri artık "Masada" siparişi verir
            HttpContext.Session.SetString(QrTokenKey, table.QrToken);
            HttpContext.Session.SetInt32(OrderTypeKey, (int)OrderType.DineIn);

            TempData["Success"] = $"Masa {table.TableNumber}'desin. Menüden seçim yapabilirsin.";
            return RedirectToAction("Index", "Product");
        }
    }
}
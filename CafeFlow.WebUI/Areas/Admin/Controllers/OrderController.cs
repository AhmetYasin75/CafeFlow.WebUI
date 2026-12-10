using CafeFlow.Business.Services;
using CafeFlow.Entity.Enums;
using Microsoft.AspNetCore.Mvc;

namespace CafeFlow.WebUI.Areas.Admin.Controllers
{
    // Admin area'sının sipariş yönetimi: liste, detay, durum güncelleme.
    [Area("Admin")]
    public class OrderController : Controller
    {
        private readonly IOrderQueryService _queryService;
        private readonly IOrderStatusService _statusService;

        public OrderController(IOrderQueryService queryService, IOrderStatusService statusService)
        {
            _queryService = queryService;
            _statusService = statusService;
        }

        // Adres: /Admin/Order  ya da  /Admin/Order?status=Preparing
        // status verilirse sadece o durumdaki siparişler listelenir.
        public async Task<IActionResult> Index(OrderStatus? status)
        {
            var orders = await _queryService.GetListAsync(status);

            // Sayfadaki süzgeç düğmelerinde hangisinin seçili olduğunu göstermek için
            ViewData["SelectedStatus"] = status;

            return View(orders);
        }

        // Adres: /Admin/Order/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var order = await _queryService.GetDetailAsync(id);

            // Adresteki id'ye ait sipariş yoksa 404 (bulunamadı)
            if (order == null)
                return NotFound();

            return View(order);
        }

        // POST: /Admin/Order/ChangeStatus -> detay sayfasındaki durum düğmeleri buraya gelir.
        // Veriyi değiştirdiği için sadece POST ile çalışır.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int id, OrderStatus newStatus)
        {
            // Elle uydurulmuş geçersiz bir sayı gelirse reddet
            if (!Enum.IsDefined(typeof(OrderStatus), newStatus))
            {
                TempData["Error"] = "Geçersiz durum.";
                return RedirectToAction(nameof(Details), new { id });
            }

            // STATE kuralı serviste uygulanır: izinsiz geçişte hata mesajı döner
            var result = await _statusService.ChangeStatusAsync(id, newStatus);

            if (result.Success)
                TempData["Success"] = "Sipariş durumu güncellendi.";
            else
                TempData["Error"] = result.Error;

            // PRG: sayfa yenilenince işlem tekrar edilmesin
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
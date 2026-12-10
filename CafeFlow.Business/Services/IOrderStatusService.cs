using CafeFlow.Business.Models;
using CafeFlow.Entity.Enums;

namespace CafeFlow.Business.Services
{
    public interface IOrderStatusService
    {
        // Siparişi yeni duruma geçirir. Geçiş izinli değilse hata döner, hiçbir şey kaydedilmez.
        Task<OperationResult> ChangeStatusAsync(int orderId, OrderStatus newStatus);
    }
}
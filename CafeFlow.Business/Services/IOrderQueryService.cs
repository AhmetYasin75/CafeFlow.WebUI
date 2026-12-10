using CafeFlow.Entity.Entities;
using CafeFlow.Entity.Enums;

namespace CafeFlow.Business.Services
{
    // Admin sipariş ekranlarının okuma servisi.
    public interface IOrderQueryService
    {
        // Sipariş listesi, en yeni en üstte. status verilirse sadece o durumdakiler gelir.
        Task<List<Order>> GetListAsync(OrderStatus? status);

        // Tek siparişin tüm detayı (müşteri, masa, satırlar, durum geçmişi). Yoksa null.
        Task<Order?> GetDetailAsync(int id);
    }
}
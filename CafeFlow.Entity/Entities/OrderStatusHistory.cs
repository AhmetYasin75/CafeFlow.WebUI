using CafeFlow.Entity.Enums;

namespace CafeFlow.Entity.Entities
{
    // OrderStatusHistories tablosu: bir siparişin durum değişikliği günlüğü.
    // Her durum geçişinde yeni bir satır eklenir, eski satırlar silinmez.
    public class OrderStatusHistory
    {
        public int Id { get; set; }

        // Hangi durumdan geçildi. İlk kayıtta (sipariş yeni alınırken)
        // önceki durum olmadığı için "OrderStatus?" yani boş olabilir.
        public OrderStatus? FromStatus { get; set; }

        // Hangi duruma geçildi.
        public OrderStatus ToStatus { get; set; }

        // Geçişin yapıldığı zaman.
        public DateTime ChangedDate { get; set; } = DateTime.Now;

        // Foreign Key + Navigation: bu kayıt hangi siparişe ait.
        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;
    }
}
using CafeFlow.Entity.Entities;
using CafeFlow.Entity.Enums;

namespace CafeFlow.Business.Patterns.Observer
{
    // Ne tür bir olay oldu?
    public enum OrderEventType
    {
        Created = 1,        // Yeni sipariş verildi
        StatusChanged = 2   // Sipariş durumu değişti
    }

    // OBSERVER deseni: Gözlemcilere iletilen olay bilgisi.
    public class OrderEvent
    {
        public OrderEventType Type { get; set; }

        // Olayın ilgili olduğu sipariş (müşteri ve masa bilgisiyle birlikte)
        public Order Order { get; set; } = null!;

        // Durum değişikliğinde: hangi durumdan hangisine geçildi
        public OrderStatus? FromStatus { get; set; }
        public OrderStatus ToStatus { get; set; }
    }
}
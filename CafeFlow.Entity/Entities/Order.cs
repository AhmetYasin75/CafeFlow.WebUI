using CafeFlow.Entity.Enums;

namespace CafeFlow.Entity.Entities
{
    // Orders tablosu: verilen her siparişin ana kaydı.
    public class Order
    {
        public int Id { get; set; }

        // Müşteriye gösterilecek okunabilir sipariş numarası (örn. "CF-1042").
        public string OrderNumber { get; set; } = string.Empty;

        // Kanal: Delivery / Pickup / DineIn
        public OrderType OrderType { get; set; }

        // Güncel durum. Yeni sipariş her zaman "Received" ile başlar.
        public OrderStatus Status { get; set; } = OrderStatus.Received;

        // Ürünlerin (seçenekler dahil) toplamı.
        public decimal Subtotal { get; set; }

        // Kanala göre hesaplanan teslimat ücreti (Strategy bunu dolduracak).
        public decimal DeliveryFee { get; set; }

        // Müşterinin ödeyeceği son tutar = Subtotal + DeliveryFee.
        public decimal TotalAmount { get; set; }

        // Müşterinin sipariş notu (zorunlu değil).
        public string? Note { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // --- İlişkiler ---

        // Siparişi veren müşteri (zorunlu).
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;

        // Sadece masa siparişinde dolu olur. "int?" = boş olabilir (nullable),
        // çünkü teslimat ve gel-al siparişinde masa yoktur.
        public int? CafeTableId { get; set; }

        // Siparişin ürün satırları.
        public List<OrderDetail> OrderDetails { get; set; } = new();

        // Siparişin durum geçişleri günlüğü.
        public List<OrderStatusHistory> StatusHistories { get; set; } = new();
        public CafeTable? CafeTable { get; set; }
    }
}
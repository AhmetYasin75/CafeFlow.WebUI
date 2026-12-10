using CafeFlow.Entity.Enums;

namespace CafeFlow.WebUI.Models
{
    // Sepet sayfasında gösterilen tek bir satır.
    // CartItem (oturumdaki Id'ler) + DB'den bulunan ad/görsel + sunucuda hesaplanan fiyat.
    public class CartLineViewModel
    {
        public Guid LineId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }

        // Seçenek özeti, Decorator zincirinden gelir (örn. "Latte, Büyük Boy, Yulaf Sütü")
        public string Description { get; set; } = string.Empty;

        // Tek adetin fiyatı (temel + seçenekler), sunucuda hesaplanır
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }

        // Satır toplamı: birim fiyat x adet
        public decimal LineTotal => UnitPrice * Quantity;
    }

    // Sepet sayfasının ana modeli.
    public class CartViewModel
    {
        public List<CartLineViewModel> Lines { get; set; } = new();

        // Ara toplam: tüm satırların toplamı.
        public decimal Subtotal => Lines.Sum(l => l.LineTotal);

        // Müşterinin seçtiği sipariş türü. Henüz seçmediyse null.
        public OrderType? SelectedOrderType { get; set; }

        // Teslimat/hizmet ücreti: Strategy deseni controller'da hesaplar.
        public decimal DeliveryFee { get; set; }

        // Genel toplam: ara toplam + ücret
        public decimal Total => Subtotal + DeliveryFee;

        public bool IsEmpty => Lines.Count == 0;
    }
}
using CafeFlow.Entity.Enums;

namespace CafeFlow.Business.Models
{
    // Business katmanına gelen "sipariş isteği".
    // WebUI'daki CartItem/CheckoutViewModel'i Business göremez (bağımlılık yönü),
    // o yüzden controller bilgileri bu sınıfa çevirip verir.
    // Doğrulama zinciri, Factory ve Builder hep bunu kullanır.
    public class OrderRequest
    {
        public OrderType OrderType { get; set; }

        // Müşteri bilgileri
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Email { get; set; }

        // Sadece teslimatta gerekli
        public string? Address { get; set; }

        // Sadece masa siparişinde gerekli: QR koddaki kod (CafeTable.QrToken)
        public string? QrToken { get; set; }

        public string? Note { get; set; }

        // Sipariş satırları (sepetten gelir). Fiyat YOK: fiyatı sunucu hesaplar.
        public List<OrderLineRequest> Lines { get; set; } = new();
    }

    // Tek bir sipariş satırı isteği: hangi ürün, kaç adet, hangi seçenekler (Id olarak).
    public class OrderLineRequest
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public int? SizeId { get; set; }
        public int? MilkId { get; set; }
        public int? ShotId { get; set; }
        public int? SyrupId { get; set; }
    }
}
namespace CafeFlow.Entity.Entities
{
    // OrderDetails tablosu: siparişin içindeki her ürün satırı.
    public class OrderDetail
    {
        public int Id { get; set; }

        // Sipariş anındaki ürün adı. Menüde sonradan değişse bile
        // geçmiş siparişte o günkü ad görünsün diye kopyalıyoruz.
        public string ProductName { get; set; } = string.Empty;

        // Seçilen özelleştirmelerin özeti (örn. "Büyük Boy, Yulaf Sütü").
        // Boş olabilir: özelleştirme yapılmamış olabilir.
        public string? SelectedOptions { get; set; }

        // Bir adet için son fiyat = ürün fiyatı + seçeneklerin ücreti.
        // Sunucuda hesaplanıp buraya yazılacak (Decorator'ın işi olacak).
        public decimal UnitPrice { get; set; }

        public int Quantity { get; set; }

        // Satır toplamı = UnitPrice * Quantity.
        public decimal LineTotal { get; set; }

        // --- İlişkiler ---

        // Bu satırın bağlı olduğu sipariş.
        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;

        // Hangi üründen oluştuğu (raporlama ve bağlantı için).
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;
    }
}
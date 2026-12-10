namespace CafeFlow.WebUI.Models
{
    // Sepetteki tek bir satır. Oturumda (Session) saklanır.
    // Fiyat tutulmaz: sadece Id'ler. Fiyatı sunucu DB'den yeniden hesaplar.
    public class CartItem
    {
        // Satırın kendi kimliği: aynı üründen farklı özelleştirmeler
        // ayrı satır olur (case şartı); silerken/adet değiştirirken bununla buluruz.
        public Guid LineId { get; set; } = Guid.NewGuid();

        public int ProductId { get; set; }
        public int Quantity { get; set; }

        // Seçenek Id'leri: seçenek seçilmediyse null (örn. pastada boyut yok,
        // ya da "Şurup yok" seçildiyse SyrupId null).
        public int? SizeId { get; set; }
        public int? MilkId { get; set; }
        public int? ShotId { get; set; }
        public int? SyrupId { get; set; }
    }
}
namespace CafeFlow.Entity.Entities
{
    // Products tablosunun C# karşılığı (menüdeki her ürün bir satır).
    public class Product
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        // Ürün detay sayfasında gösterilecek açıklama.
        public string Description { get; set; } = string.Empty;

        // Ürünün temel fiyatı (boyut/ekstra seçimi yapılmadan önceki fiyat).
        // Para için decimal kullanılır; double/float küsurat hatası yapabilir.
        public decimal BasePrice { get; set; }

        // Ürün görselinin yolu (örn. "/img/latte.jpg").
        public string? ImageUrl { get; set; }

        // Pasif ürün menüde görünmez ve sipariş edilemez.
        public bool IsActive { get; set; } = true;

        // Ana sayfadaki "öne çıkanlar" bölümünde gösterilsin mi?
        public bool IsFeatured { get; set; }

        // --- İlişki (Relationship) ---

        // Foreign Key (yabancı anahtar): Ürünün hangi kategoriye ait olduğunu tutar.
        public int CategoryId { get; set; }

        // Bu ürüne seçilebilecek özelleştirmeler (boyut, süt, şurup...).
        public List<ProductOption> Options { get; set; } = new();

        // Navigation property: kodda product.Category.Name diyerek
        // kategoriye ulaşmamızı sağlar. EF Core, CategoryId ile bunu eşleştirir.
        public Category Category { get; set; } = null!;
    }
}
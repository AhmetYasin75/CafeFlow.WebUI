using CafeFlow.Entity.Enums;

namespace CafeFlow.Entity.Entities
{
    // ProductOptions tablosu: bir ürüne seçilebilecek özelleştirmeler.
    public class ProductOption
    {
        public int Id { get; set; }

        // Seçeneğin adı (örn. "Yulaf Sütü", "Büyük Boy").
        public string Name { get; set; } = string.Empty;

        // Hangi gruba ait: boyut mu, süt mü, şurup mu...
        public OptionType OptionType { get; set; }

        // Bu seçeneğin fiyata eklediği tutar (0 olabilir, örn. orta boy).
        public decimal ExtraPrice { get; set; }

        public bool IsActive { get; set; } = true;

        // Foreign Key + Navigation: bu seçenek hangi ürüne ait.
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;
    }
}
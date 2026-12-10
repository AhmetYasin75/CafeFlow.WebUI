using CafeFlow.Entity.Entities;
using CafeFlow.Entity.Enums;

namespace CafeFlow.Business.Patterns.Decorator
{
    // DECORATOR deseni: Zinciri kuran yardımcı.
    // Sepet, sipariş ve admin ekranı fiyatı hep buradan hesaplar; böylece
    // fiyat kuralı tek yerde durur ve sunucu her seferinde aynı sonucu bulur.
    public static class ProductPriceCalculator
    {
        public static IPriceComponent Build(
            Product product, int? sizeId, int? milkId, int? shotId, int? syrupId)
        {
            // En içte ürünün temel fiyatı var
            IPriceComponent price = new BaseProductPrice(product);

            // Üstüne sırayla sarıyoruz: boyut -> süt -> shot -> şurup.
            // Seçenek seçilmemişse (null) o sarmalayıcı hiç eklenmez.
            var size = FindOption(product, sizeId, OptionType.Size);
            if (size != null) price = new SizeDecorator(price, size);

            var milk = FindOption(product, milkId, OptionType.Milk);
            if (milk != null) price = new MilkDecorator(price, milk);

            var shot = FindOption(product, shotId, OptionType.Shot);
            if (shot != null) price = new ExtraShotDecorator(price, shot);

            var syrup = FindOption(product, syrupId, OptionType.Syrup);
            if (syrup != null) price = new SyrupDecorator(price, syrup);

            return price;
        }

        // Seçeneği ürünün kendi seçenekleri içinde arar: aktif ve doğru türde olmalı.
        // Başka ürüne ait ya da yanlış türdeki bir Id bulunamaz (null döner).
        private static ProductOption? FindOption(Product product, int? optionId, OptionType type)
        {
            if (optionId == null) return null;

            return product.Options.FirstOrDefault(o =>
                o.Id == optionId && o.IsActive && o.OptionType == type);
        }
    }
}
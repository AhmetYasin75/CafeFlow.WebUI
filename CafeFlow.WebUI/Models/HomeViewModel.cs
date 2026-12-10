using CafeFlow.Entity.Entities;

namespace CafeFlow.WebUI.Models
{
    // Ana sayfanın ihtiyacı olan tüm veriyi tek pakette taşır.
    public class HomeViewModel
    {
        // "Menüyü keşfet" bölümü için aktif kategoriler.
        public List<Category> Categories { get; set; } = new();

        // "Bu hafta popüler" bölümü için öne çıkan ürünler.
        public List<Product> FeaturedProducts { get; set; } = new();
    }
}
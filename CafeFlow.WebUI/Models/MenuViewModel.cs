using CafeFlow.Entity.Entities;

namespace CafeFlow.WebUI.Models
{
    // Menü (Ürünler) sayfasının ihtiyacı olan veri.
    public class MenuViewModel
    {
        // Filtreye uyan ürünler.
        public List<Product> Products { get; set; } = new();

        // Filtre düğmeleri için aktif kategoriler.
        public List<Category> Categories { get; set; } = new();

        // Kullanıcının seçtiği filtre: sayfa yenilenince düğme seçili, kutu dolu kalsın.
        public int? SelectedCategoryId { get; set; }
        public string? Search { get; set; }
    }
}
using CafeFlow.Entity.Entities;

namespace CafeFlow.Business.Services
{
    // Ürünlerle ilgili işlerin sözleşmesi.
    public interface IProductService
    {
        // Ana sayfadaki "öne çıkanlar" için: aktif ve IsFeatured olan ürünler.
        Task<List<Product>> GetFeaturedAsync();

        // Menü sayfası için: aktif ürünler. categoryId ve search verilirse filtreler.
        // "int?" ve "string?": boş olabilir (filtre uygulanmaz).
        Task<List<Product>> GetMenuAsync(int? categoryId, string? search);

        // Ürün detayı için: ürünü kategorisi ve seçenekleriyle getirir. Yoksa null.
        Task<Product?> GetByIdAsync(int id);
    }
}
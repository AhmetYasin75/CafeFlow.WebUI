using CafeFlow.Entity.Entities;

namespace CafeFlow.Business.Services
{
    // Sözleşme: kategori servisi hangi işleri yapabilir?
    // Controller sadece bu interface'i bilir, içindeki kodu bilmez.
    public interface ICategoryService
    {
        // Admin listesi için: pasifler dahil tüm kategoriler.
        Task<List<Category>> GetAllAsync();

        // Müşteri menüsü için: sadece aktif kategoriler.
        Task<List<Category>> GetActiveAsync();

        Task<Category?> GetByIdAsync(int id);
        Task CreateAsync(Category category);
        Task UpdateAsync(Category category);

        // Silme başarısız olabilir (kategoride ürün varsa).
        // Bu yüzden sonucu ve mesajı birlikte döndürüyoruz.
        Task<(bool Success, string Message)> DeleteAsync(int id);
    }
}
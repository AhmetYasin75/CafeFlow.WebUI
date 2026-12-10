using CafeFlow.DataAccess.Context;
using CafeFlow.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace CafeFlow.Business.Services
{
    public class ProductService : IProductService
    {
        private readonly CafeFlowContext _context;

        // Dependency Injection: DbContext'i sistem verir.
        public ProductService(CafeFlowContext context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetFeaturedAsync()
        {
            return await _context.Products
                .Include(p => p.Category)                    // Kategori adını göstermek için
                .Where(p => p.IsActive && p.IsFeatured       // Pasif ürün müşteriye görünmez
                            && p.Category.IsActive)          // Pasif kategorinin ürünü de görünmez
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        public async Task<List<Product>> GetMenuAsync(int? categoryId, string? search)
        {
            // Sorguyu parça parça kuruyoruz. ToListAsync() çağrılana kadar
            // veritabanına gitmez; filtreler SQL'e çevrilir.
            var query = _context.Products
    .Include(p => p.Category)
    .Include(p => p.Options)      // <-- bu satırı ekle (özelleştirilebilir mi diye bakmak için)
    .Where(p => p.IsActive && p.Category.IsActive);


            // Kategori seçilmişse sadece o kategorinin ürünleri
            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            // Arama kelimesi varsa ad veya açıklamada geçenler
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(p => p.Name.Contains(term) || p.Description.Contains(term));
            }

            return await query
                .OrderBy(p => p.Category.DisplayOrder)
                .ThenBy(p => p.Name)
                .ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            // Sadece aktif ürünler gösterilir; seçenekleri de birlikte getiriyoruz.
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Options.Where(o => o.IsActive))
                .FirstOrDefaultAsync(p => p.Id == id && p.IsActive && p.Category.IsActive);
        }
    }
}
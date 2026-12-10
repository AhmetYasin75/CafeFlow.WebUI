using CafeFlow.DataAccess.Context;
using CafeFlow.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace CafeFlow.Business.Services
{
    // ICategoryService sözleşmesini gerçekleştiren sınıf.
    public class CategoryService : ICategoryService
    {
        private readonly CafeFlowContext _context;

        // Dependency Injection: CafeFlowContext'i biz üretmeyiz,
        // sistem bize verir (Program.cs'teki AddDbContext sayesinde).
        public CategoryService(CafeFlowContext context)
        {
            _context = context;
        }

        public async Task<List<Category>> GetAllAsync()
        {
            // Include: her kategorinin ürünlerini de getir (listede "ürün sayısı" için).
            return await _context.Categories
                .Include(c => c.Products)
                .OrderBy(c => c.DisplayOrder)
                .ToListAsync();
        }

        public async Task<List<Category>> GetActiveAsync()
        {
            return await _context.Categories
                .Include(c => c.Products)            // Ürün sayısını göstermek için
                .Where(c => c.IsActive)
                .OrderBy(c => c.DisplayOrder)
                .ToListAsync();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _context.Categories.FindAsync(id);
        }

        public async Task CreateAsync(Category category)
        {
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Category category)
        {
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
        }

        public async Task<(bool Success, string Message)> DeleteAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
                return (false, "Kategori bulunamadı.");

            // İlişki bütünlüğü: ürünü olan kategori silinemez.
            // (DbContext'te Restrict demiştik; hata fırlatmadan önce kendimiz kontrol ediyoruz.)
            bool hasProducts = await _context.Products.AnyAsync(p => p.CategoryId == id);
            if (hasProducts)
                return (false, "Bu kategoriye bağlı ürünler var, silinemez.");

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return (true, "Kategori silindi.");
        }
    }
}
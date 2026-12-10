using CafeFlow.DataAccess.Context;
using CafeFlow.Entity.Entities;
using CafeFlow.Entity.Enums;
using Microsoft.EntityFrameworkCore;

namespace CafeFlow.Business.Services
{
    public class OrderQueryService : IOrderQueryService
    {
        private readonly CafeFlowContext _context;

        public OrderQueryService(CafeFlowContext context)
        {
            _context = context;
        }

        public async Task<List<Order>> GetListAsync(OrderStatus? status)
        {
            // AsNoTracking: sadece okuyoruz, EF'in değişiklik takibine gerek yok (daha hızlı)
            var query = _context.Orders
                .AsNoTracking()
                .Include(o => o.Customer)
                .Include(o => o.CafeTable)
                .AsQueryable();

            // Durum süzgeci seçildiyse uygula
            if (status != null)
                query = query.Where(o => o.Status == status);

            return await query
                .OrderByDescending(o => o.CreatedDate)
                .ToListAsync();
        }

        public async Task<Order?> GetDetailAsync(int id)
        {
            return await _context.Orders
                .AsNoTracking()
                .Include(o => o.Customer)
                .Include(o => o.CafeTable)
                .Include(o => o.OrderDetails)
                .Include(o => o.StatusHistories)
                .FirstOrDefaultAsync(o => o.Id == id);
        }
    }
}
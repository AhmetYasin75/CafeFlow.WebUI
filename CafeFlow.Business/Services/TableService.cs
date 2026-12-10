using CafeFlow.DataAccess.Context;
using CafeFlow.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace CafeFlow.Business.Services
{
    public class TableService : ITableService
    {
        private readonly CafeFlowContext _context;

        public TableService(CafeFlowContext context)
        {
            _context = context;
        }

        public async Task<CafeTable?> GetActiveByQrTokenAsync(string qrToken)
        {
            if (string.IsNullOrWhiteSpace(qrToken))
                return null;

            // QR token veritabanında benzersiz (unique); pasif masa sipariş alamaz
            return await _context.Tables
                .FirstOrDefaultAsync(t => t.QrToken == qrToken && t.IsActive);
        }
    }
}
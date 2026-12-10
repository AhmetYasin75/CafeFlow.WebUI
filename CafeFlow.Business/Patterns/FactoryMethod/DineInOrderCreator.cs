using CafeFlow.Business.Models;
using CafeFlow.Business.Services;
using CafeFlow.DataAccess.Context;
using CafeFlow.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace CafeFlow.Business.Patterns.FactoryMethod
{
    // FACTORY METHOD deseni: QR masadan sipariş üreticisi.
    // Kanala özgü iş: QR koduyla masayı bulur ve siparişe bağlar.
    public class DineInOrderCreator : OrderCreator
    {
        private readonly CafeFlowContext _context;

        public DineInOrderCreator(IProductService productService, CafeFlowContext context)
            : base(productService)
        {
            _context = context;
        }

        protected override async Task ApplyChannelRulesAsync(Order order, Customer customer, OrderRequest request)
        {
            // QR'ın geçerli olduğunu doğrulama zinciri kontrol etti; burada masayı bulup bağlıyoruz
            var table = await _context.Tables
                .FirstOrDefaultAsync(t => t.QrToken == request.QrToken && t.IsActive)
                ?? throw new InvalidOperationException("Masa bulunamadı.");

            order.CafeTable = table;
        }
    }
}
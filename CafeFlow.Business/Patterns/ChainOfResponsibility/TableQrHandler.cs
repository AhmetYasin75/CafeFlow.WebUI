using CafeFlow.Business.Models;
using CafeFlow.DataAccess.Context;
using CafeFlow.Entity.Enums;
using Microsoft.EntityFrameworkCore;

namespace CafeFlow.Business.Patterns.ChainOfResponsibility
{
    // CHAIN OF RESPONSIBILITY deseni: Masa QR bekçisi.
    // Sadece masa siparişinde çalışır: QR kodu veritabanında aktif bir masayla eşleşmeli.
    // Case şartı: QR bağlantısı masa kaydıyla (CafeTable.QrToken) doğrulanır.
    public class TableQrHandler : OrderValidationHandler
    {
        private readonly CafeFlowContext _context;

        public TableQrHandler(CafeFlowContext context)
        {
            _context = context;
        }

        protected override async Task<ValidationResult> ValidateAsync(OrderRequest request)
        {
            // Teslimat ve gel-al siparişinde masa gerekmez, kontrol atlanır
            if (request.OrderType != OrderType.DineIn)
                return ValidationResult.Ok();

            if (string.IsNullOrWhiteSpace(request.QrToken))
                return ValidationResult.Fail("Masadan sipariş için masadaki QR kodunu okutmalısın.");

            var masaVar = await _context.Tables
                .AnyAsync(t => t.QrToken == request.QrToken && t.IsActive);

            return masaVar
                ? ValidationResult.Ok()
                : ValidationResult.Fail("QR kodu geçerli bir masayla eşleşmedi.");
        }
    }
}
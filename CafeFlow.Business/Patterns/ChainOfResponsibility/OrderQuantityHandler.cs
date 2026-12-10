using CafeFlow.Business.Models;

namespace CafeFlow.Business.Patterns.ChainOfResponsibility
{
    // CHAIN OF RESPONSIBILITY deseni: Miktar bekçisi.
    // Sepet boş olmasın, her satırın adedi 1-20 arasında olsun.
    // İstemciden gelen adede güvenmiyoruz, sunucuda tekrar kontrol ediyoruz.
    public class OrderQuantityHandler : OrderValidationHandler
    {
        public const int MaxQuantity = 20;

        protected override Task<ValidationResult> ValidateAsync(OrderRequest request)
        {
            if (request.Lines.Count == 0)
                return Task.FromResult(ValidationResult.Fail("Sepetin boş, sipariş verilemez."));

            if (request.Lines.Any(l => l.Quantity < 1 || l.Quantity > MaxQuantity))
                return Task.FromResult(ValidationResult.Fail($"Her ürünün adedi 1 ile {MaxQuantity} arasında olmalı."));

            return Task.FromResult(ValidationResult.Ok());
        }
    }
}
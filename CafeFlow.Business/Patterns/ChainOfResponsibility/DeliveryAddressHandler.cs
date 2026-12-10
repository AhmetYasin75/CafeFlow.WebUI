using CafeFlow.Business.Models;
using CafeFlow.Entity.Enums;

namespace CafeFlow.Business.Patterns.ChainOfResponsibility
{
    // CHAIN OF RESPONSIBILITY deseni: Adres bekçisi.
    // Sadece teslimat siparişinde çalışır: adres boş olmasın.
    // Diğer sipariş türlerinde kontrol yapmaz, işi sıradaki halkaya bırakır.
    public class DeliveryAddressHandler : OrderValidationHandler
    {
        protected override Task<ValidationResult> ValidateAsync(OrderRequest request)
        {
            if (request.OrderType == OrderType.Delivery &&
                string.IsNullOrWhiteSpace(request.Address))
            {
                return Task.FromResult(ValidationResult.Fail("Teslimat için adres yazmalısın."));
            }

            return Task.FromResult(ValidationResult.Ok());
        }
    }
}
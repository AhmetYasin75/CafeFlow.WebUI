using CafeFlow.Business.Models;
using CafeFlow.Business.Patterns.ChainOfResponsibility;
using CafeFlow.DataAccess.Context;

namespace CafeFlow.Business.Services
{
    // CHAIN OF RESPONSIBILITY deseni: Zinciri kuran ve çalıştıran servis.
    public class OrderValidationService : IOrderValidationService
    {
        private readonly OrderValidationHandler _chain;

        public OrderValidationService(IProductService productService, CafeFlowContext context)
        {
            // Bekçileri oluştur
            var quantity = new OrderQuantityHandler();
            var availability = new ProductAvailabilityHandler(productService);
            var address = new DeliveryAddressHandler();
            var tableQr = new TableQrHandler(context);
            var amount = new OrderAmountHandler(productService);

            // Sıra: önce ucuz kontroller, sonra veritabanına gidenler.
            // SetNext, bağlanan halkayı döndürdüğü için tek satırda zincir kurulur.
            quantity
                .SetNext(availability)
                .SetNext(address)
                .SetNext(tableQr)
                .SetNext(amount);

            // Zincirin girişi ilk halka
            _chain = quantity;
        }

        public Task<ValidationResult> ValidateAsync(OrderRequest request)
            => _chain.HandleAsync(request);
    }
}
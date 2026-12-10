using CafeFlow.Business.Models;
using CafeFlow.Business.Services;
using CafeFlow.Entity.Entities;

namespace CafeFlow.Business.Patterns.FactoryMethod
{
    // FACTORY METHOD deseni: Online teslimat siparişi üreticisi.
    // Kanala özgü iş: teslimat adresini müşteri kaydına yazar.
    public class DeliveryOrderCreator : OrderCreator
    {
        public DeliveryOrderCreator(IProductService productService) : base(productService)
        {
        }

        protected override Task ApplyChannelRulesAsync(Order order, Customer customer, OrderRequest request)
        {
            // Adresin boş olmadığını doğrulama zinciri zaten kontrol etti
            customer.Address = request.Address!.Trim();
            return Task.CompletedTask;
        }
    }
}
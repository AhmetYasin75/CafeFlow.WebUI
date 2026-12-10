using CafeFlow.Business.Models;
using CafeFlow.Business.Services;
using CafeFlow.Entity.Entities;

namespace CafeFlow.Business.Patterns.FactoryMethod
{
    // FACTORY METHOD deseni: Gel-Al siparişi üreticisi.
    // Kanala özgü bir ek iş yok: adres ve masa bilgisi tutulmaz.
    public class PickupOrderCreator : OrderCreator
    {
        public PickupOrderCreator(IProductService productService) : base(productService)
        {
        }

        protected override Task ApplyChannelRulesAsync(Order order, Customer customer, OrderRequest request)
        {
            // Adres ve masa boş kalır
            return Task.CompletedTask;
        }
    }
}
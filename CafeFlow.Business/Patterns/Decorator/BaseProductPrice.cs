using CafeFlow.Entity.Entities;

namespace CafeFlow.Business.Patterns.Decorator
{
    // DECORATOR deseni: Temel parça (Concrete Component).
    // Zincirin en içi: ürünün seçenek eklenmemiş hali.
    public class BaseProductPrice : IPriceComponent
    {
        private readonly Product _product;

        public BaseProductPrice(Product product)
        {
            _product = product;
        }

        // Fiyat sunucuda DB'deki üründen gelir; istemciden gelen fiyata güvenilmez.
        public decimal GetPrice() => _product.BasePrice;

        public string GetDescription() => _product.Name;
    }
}
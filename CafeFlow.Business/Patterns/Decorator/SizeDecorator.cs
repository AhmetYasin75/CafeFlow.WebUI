using CafeFlow.Entity.Entities;

namespace CafeFlow.Business.Patterns.Decorator
{
    // DECORATOR deseni: Somut sarmalayıcı - boyut (küçük/orta/büyük).
    public class SizeDecorator : PriceDecorator
    {
        public SizeDecorator(IPriceComponent inner, ProductOption sizeOption)
            : base(inner, sizeOption)
        {
        }
    }
}
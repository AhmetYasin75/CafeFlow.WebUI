using CafeFlow.Entity.Entities;

namespace CafeFlow.Business.Patterns.Decorator
{
    // DECORATOR deseni: Somut sarmalayıcı - süt çeşidi (yulaf, badem...).
    public class MilkDecorator : PriceDecorator
    {
        public MilkDecorator(IPriceComponent inner, ProductOption milkOption)
            : base(inner, milkOption)
        {
        }
    }
}
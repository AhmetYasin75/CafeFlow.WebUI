using CafeFlow.Entity.Entities;

namespace CafeFlow.Business.Patterns.Decorator
{
    // DECORATOR deseni: Somut sarmalayıcı - şurup (vanilya, karamel...).
    public class SyrupDecorator : PriceDecorator
    {
        public SyrupDecorator(IPriceComponent inner, ProductOption syrupOption)
            : base(inner, syrupOption)
        {
        }
    }
}
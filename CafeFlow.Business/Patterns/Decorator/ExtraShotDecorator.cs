using CafeFlow.Entity.Entities;

namespace CafeFlow.Business.Patterns.Decorator
{
    // DECORATOR deseni: Somut sarmalayıcı (Concrete Decorator) - ekstra shot.
    // Tüm iş PriceDecorator'da yapılır; bu sınıf "bu bir shot sarmalayıcısıdır" diye
    // türünü belirtir. Yeni bir ek (krema gibi) çıkarsa buna benzer bir sınıf yeter.
    public class ExtraShotDecorator : PriceDecorator
    {
        public ExtraShotDecorator(IPriceComponent inner, ProductOption shotOption)
            : base(inner, shotOption)
        {
        }
    }
}
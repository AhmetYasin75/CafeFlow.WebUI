using CafeFlow.Entity.Entities;

namespace CafeFlow.Business.Patterns.Decorator
{
    // DECORATOR deseni: Sarmalayıcıların ortak şablonu (Decorator).
    // İçindeki parçayı (_inner) saklar ve bir seçeneğin (süt, shot...) ek ücretini üstüne ekler.
    // "abstract": doğrudan kullanılmaz, shot/süt gibi alt sınıflar bundan türetilir.
    public abstract class PriceDecorator : IPriceComponent
    {
        private readonly IPriceComponent _inner;
        private readonly ProductOption _option;

        protected PriceDecorator(IPriceComponent inner, ProductOption option)
        {
            _inner = inner;
            _option = option;
        }

        // Önce içtekinin fiyatı, üstüne bu seçeneğin ek ücreti.
        // Ek ücret DB'deki seçenekten gelir; istemciden gelen fiyata güvenilmez.
        public decimal GetPrice() => _inner.GetPrice() + _option.ExtraPrice;

        // İçtekinin açıklamasına bu seçeneğin adı eklenir.
        public string GetDescription() => $"{_inner.GetDescription()}, {_option.Name}";
    }
}
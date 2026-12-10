using CafeFlow.Business.Models;

namespace CafeFlow.Business.Patterns.ChainOfResponsibility
{
    // CHAIN OF RESPONSIBILITY deseni: Bekçilerin ortak şablonu (Handler).
    // Her bekçi kendi kontrolünü yapar (ValidateAsync). Geçerse isteği zincirdeki
    // sonraki bekçiye verir; geçmezse zinciri keser ve hatayı döndürür.
    public abstract class OrderValidationHandler
    {
        private OrderValidationHandler? _next;

        // Sonraki halkayı bağlar. Dönen değer o halkanın kendisidir,
        // böylece zincir tek satırda kurulabilir: a.SetNext(b).SetNext(c)
        public OrderValidationHandler SetNext(OrderValidationHandler next)
        {
            _next = next;
            return next;
        }

        // Zincirin giriş noktası: önce kendi kontrolünü yapar, sonra sıradakine geçer.
        public async Task<ValidationResult> HandleAsync(OrderRequest request)
        {
            var result = await ValidateAsync(request);

            // Bu halka sorun bulduysa zincir burada biter
            if (!result.IsValid)
                return result;

            // Sorun yoksa sıradaki halkaya devret; sıra bittiyse her şey geçerli
            return _next != null
                ? await _next.HandleAsync(request)
                : ValidationResult.Ok();
        }

        // Alt sınıflar yalnızca kendi kontrolünü buraya yazar.
        protected abstract Task<ValidationResult> ValidateAsync(OrderRequest request);
    }
}
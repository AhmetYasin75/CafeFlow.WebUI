using CafeFlow.Business.Models;
using CafeFlow.Business.Patterns.Decorator;
using CafeFlow.Business.Services;

namespace CafeFlow.Business.Patterns.ChainOfResponsibility
{
    // CHAIN OF RESPONSIBILITY deseni: Tutar bekçisi.
    // Sunucuda hesaplanan sipariş tutarı (Decorator zinciriyle) sıfırdan büyük
    // ve makul bir üst sınırın altında olmalı.
    public class OrderAmountHandler : OrderValidationHandler
    {
        // Yanlışlıkla/kötü niyetle aşırı büyük sipariş verilmesin diye üst sınır
        public const decimal MaxOrderAmount = 10000m;

        private readonly IProductService _productService;

        public OrderAmountHandler(IProductService productService)
        {
            _productService = productService;
        }

        protected override async Task<ValidationResult> ValidateAsync(OrderRequest request)
        {
            decimal subtotal = 0;

            foreach (var line in request.Lines)
            {
                var product = await _productService.GetByIdAsync(line.ProductId);
                if (product == null)
                    continue; // ürün kontrolü önceki bekçinin işi

                // Fiyat DB'den, Decorator zinciriyle hesaplanır
                var price = ProductPriceCalculator.Build(
                    product, line.SizeId, line.MilkId, line.ShotId, line.SyrupId);

                subtotal += price.GetPrice() * line.Quantity;
            }

            if (subtotal <= 0)
                return ValidationResult.Fail("Sipariş tutarı geçersiz.");

            if (subtotal > MaxOrderAmount)
                return ValidationResult.Fail($"Tek siparişin tutarı en fazla {MaxOrderAmount:N0} ₺ olabilir.");

            return ValidationResult.Ok();
        }
    }
}
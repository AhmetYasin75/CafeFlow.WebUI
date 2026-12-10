using CafeFlow.Business.Models;
using CafeFlow.Business.Services;
using CafeFlow.Entity.Enums;

namespace CafeFlow.Business.Patterns.ChainOfResponsibility
{
    // CHAIN OF RESPONSIBILITY deseni: Ürün uygunluk bekçisi.
    // Her satırın ürünü hâlâ satışta mı (aktif ürün + aktif kategori) ve
    // seçilen seçenekler bu ürüne ait, aktif ve doğru türde mi?
    public class ProductAvailabilityHandler : OrderValidationHandler
    {
        private readonly IProductService _productService;

        public ProductAvailabilityHandler(IProductService productService)
        {
            _productService = productService;
        }

        protected override async Task<ValidationResult> ValidateAsync(OrderRequest request)
        {
            foreach (var line in request.Lines)
            {
                // Servis pasif ürün ya da pasif kategorideki ürün için null döndürür
                var product = await _productService.GetByIdAsync(line.ProductId);
                if (product == null)
                    return ValidationResult.Fail("Sepetindeki bir ürün artık satışta değil. Sepetini kontrol et.");

                bool Gecerli(int? optionId, OptionType tur) =>
                    optionId == null ||
                    product.Options.Any(o => o.Id == optionId && o.IsActive && o.OptionType == tur);

                if (!Gecerli(line.SizeId, OptionType.Size) ||
                    !Gecerli(line.MilkId, OptionType.Milk) ||
                    !Gecerli(line.ShotId, OptionType.Shot) ||
                    !Gecerli(line.SyrupId, OptionType.Syrup))
                {
                    return ValidationResult.Fail($"{product.Name} için seçilen bir seçenek artık geçerli değil.");
                }
            }

            return ValidationResult.Ok();
        }
    }
}
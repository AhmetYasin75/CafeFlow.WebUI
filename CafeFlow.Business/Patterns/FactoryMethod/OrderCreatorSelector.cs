using CafeFlow.Business.Services;
using CafeFlow.DataAccess.Context;
using CafeFlow.Entity.Enums;

namespace CafeFlow.Business.Patterns.FactoryMethod
{
    // FACTORY METHOD deseni: Sipariş türüne göre doğru üreticiyi seçer.
    // Yeni bir kanal eklenirse (enum'a yeni değer + yeni alt sınıf) buraya bir satır eklenir.
    // Strategy'deki seçiciden farkı: bu sınıf servis ve DbContext ister,
    // o yüzden static değil; DI ile verilecek.
    public class OrderCreatorSelector
    {
        private readonly IProductService _productService;
        private readonly CafeFlowContext _context;

        public OrderCreatorSelector(IProductService productService, CafeFlowContext context)
        {
            _productService = productService;
            _context = context;
        }

        public OrderCreator Select(OrderType orderType)
        {
            return orderType switch
            {
                OrderType.Delivery => new DeliveryOrderCreator(_productService),
                OrderType.Pickup => new PickupOrderCreator(_productService),
                OrderType.DineIn => new DineInOrderCreator(_productService, _context),

                // Enum'a yeni değer eklenip burası unutulursa sessizce yanlış nesne
                // üretmek yerine hemen hata versin.
                _ => throw new ArgumentOutOfRangeException(
                    nameof(orderType), orderType, "Bu sipariş türü için üretici tanımlı değil.")
            };
        }
    }
}
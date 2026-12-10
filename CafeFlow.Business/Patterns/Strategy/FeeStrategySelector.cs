using CafeFlow.Entity.Enums;

namespace CafeFlow.Business.Patterns.Strategy
{
    // STRATEGY deseni: Sipariş türüne göre doğru ücret kuralını seçer.
    // Yeni bir kanal eklenirse (enum'a yeni değer) sadece buraya bir satır eklenir.
    public static class FeeStrategySelector
    {
        public static IDeliveryFeeStrategy Select(OrderType orderType)
        {
            return orderType switch
            {
                OrderType.Delivery => new HomeDeliveryFeeStrategy(),
                OrderType.Pickup => new PickupFeeStrategy(),
                OrderType.DineIn => new DineInFeeStrategy(),

                // Enum'a yeni değer eklenip burası unutulursa sessizce yanlış ücret
                // hesaplamak yerine hemen hata versin.
                _ => throw new ArgumentOutOfRangeException(
                    nameof(orderType), orderType, "Bu sipariş türü için ücret kuralı tanımlı değil.")
            };
        }
    }
}
namespace CafeFlow.Business.Patterns.Strategy
{
    // STRATEGY deseni: Online teslimat kuralı.
    // Sabit ücret var; ara toplam belli bir tutarı geçince teslimat ücretsiz olur.
    public class HomeDeliveryFeeStrategy : IDeliveryFeeStrategy
    {
        public const decimal DeliveryFee = 30m;          // ₺30 teslimat ücreti
        public const decimal FreeDeliveryFrom = 600m;    // ₺600 ve üstü ücretsiz

        public decimal CalculateFee(decimal subtotal)
        {
            return subtotal >= FreeDeliveryFrom ? 0m : DeliveryFee;
        }
    }
}
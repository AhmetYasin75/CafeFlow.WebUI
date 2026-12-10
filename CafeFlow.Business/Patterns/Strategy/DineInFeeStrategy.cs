namespace CafeFlow.Business.Patterns.Strategy
{
    // STRATEGY deseni: QR masadan sipariş kuralı. Kafede yenildiği için ücret yok.
    public class DineInFeeStrategy : IDeliveryFeeStrategy
    {
        public decimal CalculateFee(decimal subtotal) => 0m;
    }
}
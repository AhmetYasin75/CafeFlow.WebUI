namespace CafeFlow.Business.Patterns.Strategy
{
    // STRATEGY deseni: Gel-al kuralı. Müşteri kendisi aldığı için ücret yok.
    public class PickupFeeStrategy : IDeliveryFeeStrategy
    {
        public decimal CalculateFee(decimal subtotal) => 0m;
    }
}
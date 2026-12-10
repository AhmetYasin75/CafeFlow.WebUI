using CafeFlow.Entity.Enums;

namespace CafeFlow.Business.Patterns.State
{
    // STATE deseni: Alındı. Sipariş yeni geldi; hazırlanmaya başlanabilir ya da iptal edilebilir.
    public class ReceivedState : OrderState
    {
        public override OrderStatus Status => OrderStatus.Received;
        public override string DisplayName => "Alındı";
        public override IReadOnlyList<OrderStatus> AllowedNext =>
            new[] { OrderStatus.Preparing, OrderStatus.Cancelled };
    }
}
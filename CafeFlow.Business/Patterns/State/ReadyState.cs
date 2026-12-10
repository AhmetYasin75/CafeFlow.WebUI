using CafeFlow.Entity.Enums;

namespace CafeFlow.Business.Patterns.State
{
    // STATE deseni: Hazır. Teslim edilebilir ya da (alınmadıysa) iptal edilebilir.
    public class ReadyState : OrderState
    {
        public override OrderStatus Status => OrderStatus.Ready;
        public override string DisplayName => "Hazır";
        public override IReadOnlyList<OrderStatus> AllowedNext =>
            new[] { OrderStatus.Delivered, OrderStatus.Cancelled };
    }
}
using CafeFlow.Entity.Enums;

namespace CafeFlow.Business.Patterns.State
{
    // STATE deseni: Hazırlanıyor. Mutfakta; hazır olabilir ya da iptal edilebilir.
    public class PreparingState : OrderState
    {
        public override OrderStatus Status => OrderStatus.Preparing;
        public override string DisplayName => "Hazırlanıyor";
        public override IReadOnlyList<OrderStatus> AllowedNext =>
            new[] { OrderStatus.Ready, OrderStatus.Cancelled };
    }
}
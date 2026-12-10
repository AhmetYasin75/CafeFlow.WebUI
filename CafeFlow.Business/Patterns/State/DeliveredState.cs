using CafeFlow.Entity.Enums;

namespace CafeFlow.Business.Patterns.State
{
    // STATE deseni: Teslim Edildi. Son durum; buradan hiçbir yere geçilemez.
    public class DeliveredState : OrderState
    {
        public override OrderStatus Status => OrderStatus.Delivered;
        public override string DisplayName => "Teslim Edildi";
        public override IReadOnlyList<OrderStatus> AllowedNext => Array.Empty<OrderStatus>();
    }
}
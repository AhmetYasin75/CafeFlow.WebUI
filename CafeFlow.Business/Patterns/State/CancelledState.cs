using CafeFlow.Entity.Enums;

namespace CafeFlow.Business.Patterns.State
{
    // STATE deseni: İptal. Son durum; iptal edilen sipariş tekrar açılamaz.
    public class CancelledState : OrderState
    {
        public override OrderStatus Status => OrderStatus.Cancelled;
        public override string DisplayName => "İptal";
        public override IReadOnlyList<OrderStatus> AllowedNext => Array.Empty<OrderStatus>();
    }
}
using CafeFlow.Entity.Enums;

namespace CafeFlow.Business.Patterns.State
{
    // STATE deseni: Durumların ortak şablonu.
    // Her durum kendi adını ve "buradan hangi durumlara geçilebilir" listesini bilir.
    public abstract class OrderState
    {
        // Bu sınıf hangi durumu temsil ediyor
        public abstract OrderStatus Status { get; }

        // Ekranda gösterilecek Türkçe ad
        public abstract string DisplayName { get; }

        // Bu durumdan geçilebilecek durumlar
        public abstract IReadOnlyList<OrderStatus> AllowedNext { get; }

        public bool CanMoveTo(OrderStatus next) => AllowedNext.Contains(next);

        // Geçilebilecek durum yoksa bu son durumdur (Teslim Edildi / İptal)
        public bool IsFinal => AllowedNext.Count == 0;
    }
}
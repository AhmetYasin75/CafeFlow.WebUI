using CafeFlow.Entity.Enums;

namespace CafeFlow.Business.Patterns.State
{
    // STATE deseni: Durum değerinden (enum) ilgili durum sınıfını bulur.
    // Yeni bir durum eklenirse (enum'a yeni değer + yeni sınıf) buraya bir satır eklenir.
    public static class OrderStateResolver
    {
        public static OrderState Resolve(OrderStatus status)
        {
            return status switch
            {
                OrderStatus.Received => new ReceivedState(),
                OrderStatus.Preparing => new PreparingState(),
                OrderStatus.Ready => new ReadyState(),
                OrderStatus.Delivered => new DeliveredState(),
                OrderStatus.Cancelled => new CancelledState(),

                // Enum'a yeni değer eklenip burası unutulursa sessizce yanlış çalışmak
                // yerine hemen hata versin.
                _ => throw new ArgumentOutOfRangeException(
                    nameof(status), status, "Bu durum için kural tanımlı değil.")
            };
        }
    }
}
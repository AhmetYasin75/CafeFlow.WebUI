namespace CafeFlow.Business.Patterns.Observer
{
    // OBSERVER deseni: Yayıncının (Subject) sözleşmesi.
    // Sipariş servisi sadece bunu bilir: "olayı yayınla".
    public interface IOrderEventPublisher
    {
        void Publish(OrderEvent orderEvent);
    }
}
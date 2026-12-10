namespace CafeFlow.Business.Patterns.Observer
{
    // OBSERVER deseni: Gözlemcilerin ortak sözleşmesi.
    // Mutfak, kasa, müşteri bildirimi bu sözleşmeye uyar; olay olunca Update çağrılır.
    public interface IOrderObserver
    {
        void Update(OrderEvent orderEvent);
    }
}
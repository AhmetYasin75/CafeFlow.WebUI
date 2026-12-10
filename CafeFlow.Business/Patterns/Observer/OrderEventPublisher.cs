namespace CafeFlow.Business.Patterns.Observer
{
    // OBSERVER deseni: Yayıncı (Subject).
    // Kayıtlı bütün gözlemcileri tutar, olay gelince hepsine haber verir.
    // Gözlemci listesi DI sisteminden gelir: Program.cs'e kayıt edilen her
    // IOrderObserver otomatik olarak bu listeye girer.
    public class OrderEventPublisher : IOrderEventPublisher
    {
        private readonly IEnumerable<IOrderObserver> _observers;

        public OrderEventPublisher(IEnumerable<IOrderObserver> observers)
        {
            _observers = observers;
        }

        public void Publish(OrderEvent orderEvent)
        {
            foreach (var observer in _observers)
            {
                observer.Update(orderEvent);
            }
        }
    }
}
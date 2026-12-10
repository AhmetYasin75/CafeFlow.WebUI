using CafeFlow.Business.Patterns.State;
using CafeFlow.DataAccess.Context;
using CafeFlow.Entity.Entities;
using CafeFlow.Entity.Enums;

namespace CafeFlow.Business.Patterns.Observer
{
    // OBSERVER deseni: Müşteri bilgilendirme gözlemcisi.
    // SİMÜLASYON: gerçek SMS/e-posta gönderilmez, sadece bildirim kaydı oluşur.
    public class CustomerNotificationObserver : IOrderObserver
    {
        private readonly CafeFlowContext _context;

        public CustomerNotificationObserver(CafeFlowContext context)
        {
            _context = context;
        }

        public void Update(OrderEvent e)
        {
            string message;

            if (e.Type == OrderEventType.Created)
            {
                message = $"Siparişin alındı. Sipariş numaran: {e.Order.OrderNumber}";
            }
            else
            {
                // Durumun Türkçe adını State sınıfından alıyoruz
                var durum = OrderStateResolver.Resolve(e.ToStatus).DisplayName;
                message = $"{e.Order.OrderNumber} siparişinin durumu: {durum}";
            }

            _context.Notifications.Add(new Notification
            {
                Message = message,
                Target = NotificationTarget.Customer,
                Order = e.Order
            });
        }
    }
}
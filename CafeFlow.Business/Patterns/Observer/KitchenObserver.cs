using CafeFlow.DataAccess.Context;
using CafeFlow.Entity.Entities;
using CafeFlow.Entity.Enums;

namespace CafeFlow.Business.Patterns.Observer
{
    // OBSERVER deseni: Mutfak gözlemcisi.
    // Yeni siparişi ve iptali mutfağa bildirir.
    public class KitchenObserver : IOrderObserver
    {
        private readonly CafeFlowContext _context;

        public KitchenObserver(CafeFlowContext context)
        {
            _context = context;
        }

        public void Update(OrderEvent e)
        {
            string? message = null;

            if (e.Type == OrderEventType.Created)
            {
                var adet = e.Order.OrderDetails.Sum(d => d.Quantity);
                var kanal = e.Order.OrderType switch
                {
                    OrderType.Delivery => "Teslimat",
                    OrderType.Pickup => "Gel-Al",
                    _ => $"Masa {e.Order.CafeTable?.TableNumber}"
                };
                message = $"Yeni sipariş {e.Order.OrderNumber} ({kanal}): {adet} ürün hazırlanacak.";
            }
            else if (e.ToStatus == OrderStatus.Cancelled)
            {
                message = $"{e.Order.OrderNumber} siparişi iptal edildi, hazırlamayı durdurun.";
            }

            if (message == null)
                return;

            // Sadece ekler; kaydetmeyi (SaveChanges) sipariş servisi yapar, böylece
            // bildirim siparişle aynı transaction içinde kaydolur.
            _context.Notifications.Add(new Notification
            {
                Message = message,
                Target = NotificationTarget.Kitchen,
                Order = e.Order
            });
        }
    }
}
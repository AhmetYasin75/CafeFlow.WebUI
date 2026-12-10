using System.Globalization;
using CafeFlow.DataAccess.Context;
using CafeFlow.Entity.Entities;
using CafeFlow.Entity.Enums;

namespace CafeFlow.Business.Patterns.Observer
{
    // OBSERVER deseni: Kasa gözlemcisi.
    // Yeni sipariş tutarını, teslimi ve iptali kasaya bildirir.
    public class CashierObserver : IOrderObserver
    {
        private static readonly CultureInfo Tr = new("tr-TR");

        private readonly CafeFlowContext _context;

        public CashierObserver(CafeFlowContext context)
        {
            _context = context;
        }

        public void Update(OrderEvent e)
        {
            string? message = null;

            if (e.Type == OrderEventType.Created)
            {
                message = $"{e.Order.OrderNumber} siparişi alındı. Tutar: {e.Order.TotalAmount.ToString("C2", Tr)}";
            }
            else if (e.ToStatus == OrderStatus.Delivered)
            {
                message = $"{e.Order.OrderNumber} teslim edildi. Tutar: {e.Order.TotalAmount.ToString("C2", Tr)}";
            }
            else if (e.ToStatus == OrderStatus.Cancelled)
            {
                message = $"{e.Order.OrderNumber} siparişi iptal edildi, tahsilat yapılmayacak.";
            }

            if (message == null)
                return;

            _context.Notifications.Add(new Notification
            {
                Message = message,
                Target = NotificationTarget.Cashier,
                Order = e.Order
            });
        }
    }
}
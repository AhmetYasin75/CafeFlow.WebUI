using CafeFlow.Business.Models;
using CafeFlow.Business.Patterns.Observer;
using CafeFlow.Business.Patterns.State;
using CafeFlow.DataAccess.Context;
using CafeFlow.Entity.Entities;
using CafeFlow.Entity.Enums;
using Microsoft.EntityFrameworkCore;

namespace CafeFlow.Business.Services
{
    // Sipariş durumunu yöneten servis: State ile kontrol et -> güncelle -> haber ver -> kaydet.
    public class OrderStatusService : IOrderStatusService
    {
        private readonly CafeFlowContext _context;
        private readonly IOrderEventPublisher _publisher;

        public OrderStatusService(CafeFlowContext context, IOrderEventPublisher publisher)
        {
            _context = context;
            _publisher = publisher;
        }

        public async Task<OperationResult> ChangeStatusAsync(int orderId, OrderStatus newStatus)
        {
            // Gözlemciler müşteri ve masa bilgisini kullanır, o yüzden birlikte getiriyoruz
            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.CafeTable)
                .Include(o => o.OrderDetails)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
                return OperationResult.Fail("Sipariş bulunamadı.");

            // STATE: şu anki durumun sınıfı, istenen duruma geçişe izin veriyor mu?
            var current = OrderStateResolver.Resolve(order.Status);
            if (!current.CanMoveTo(newStatus))
            {
                var target = OrderStateResolver.Resolve(newStatus).DisplayName;
                return OperationResult.Fail(
                    $"{current.DisplayName} durumundaki sipariş \"{target}\" durumuna geçirilemez.");
            }

            var oldStatus = order.Status;
            order.Status = newStatus;

            // Her geçişte günlüğe yeni satır eklenir, eskiler silinmez
            order.StatusHistories.Add(new OrderStatusHistory
            {
                FromStatus = oldStatus,
                ToStatus = newStatus
            });

            // TRANSACTION: durum, günlük ve bildirimler birlikte kaydolur
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // OBSERVER: "durum değişti" olayını yayınla (bildirimleri ekler, kaydı biz yapıyoruz)
                _publisher.Publish(new OrderEvent
                {
                    Type = OrderEventType.StatusChanged,
                    Order = order,
                    FromStatus = oldStatus,
                    ToStatus = newStatus
                });

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }

            return OperationResult.Ok();
        }
    }
}
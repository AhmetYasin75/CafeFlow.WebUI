using CafeFlow.Business.Models;
using CafeFlow.Business.Patterns.FactoryMethod;
using CafeFlow.Business.Patterns.Observer;
using CafeFlow.DataAccess.Context;
using CafeFlow.Entity.Entities;
using CafeFlow.Entity.Enums;

namespace CafeFlow.Business.Services
{
    // Siparişi baştan sona yöneten servis: doğrula -> üret -> haber ver -> kaydet.
    public class OrderService : IOrderService
    {
        private readonly IOrderValidationService _validationService;
        private readonly OrderCreatorSelector _creatorSelector;
        private readonly IOrderEventPublisher _publisher;
        private readonly CafeFlowContext _context;

        public OrderService(
            IOrderValidationService validationService,
            OrderCreatorSelector creatorSelector,
            IOrderEventPublisher publisher,
            CafeFlowContext context)
        {
            _validationService = validationService;
            _creatorSelector = creatorSelector;
            _publisher = publisher;
            _context = context;
        }

        public async Task<PlaceOrderResult> PlaceOrderAsync(OrderRequest request)
        {
            // 1) CHAIN OF RESPONSIBILITY: doğrulama zinciri. Sorun varsa kaydetmeden dön.
            var validation = await _validationService.ValidateAsync(request);
            if (!validation.IsValid)
                return PlaceOrderResult.Fail(validation.Error!);

            // 2) FACTORY METHOD: sipariş türüne göre doğru üretici siparişi hazırlar
            //    (fiyat Decorator ile, ücret Strategy ile hesaplanır).
            var creator = _creatorSelector.Select(request.OrderType);
            var order = await creator.CreateAsync(request);

            // 3) Durum günlüğünün ilk kaydı: önceki durum yok, "Alındı"ya geçildi.
            order.StatusHistories.Add(new OrderStatusHistory
            {
                FromStatus = null,
                ToStatus = OrderStatus.Received
            });

            // 4) TRANSACTION: sipariş, müşteri, satırlar, durum kaydı ve bildirimler birlikte kaydolur.
            //    Biri hata verirse hiçbiri kaydolmaz (yarım sipariş kalmaz).
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                _context.Orders.Add(order);

                // 5) OBSERVER: "yeni sipariş" olayını yayınla. Mutfak, kasa ve müşteri
                //    gözlemcileri bildirimlerini ekler. Kaydı aşağıdaki SaveChanges yapar.
                _publisher.Publish(new OrderEvent
                {
                    Type = OrderEventType.Created,
                    Order = order,
                    ToStatus = OrderStatus.Received
                });

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }

            return PlaceOrderResult.Ok(order.Id, order.OrderNumber);
        }
    }
}
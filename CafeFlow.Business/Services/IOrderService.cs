using CafeFlow.Business.Models;

namespace CafeFlow.Business.Services
{
    // Controller'ın tek bildiği şey: "bu siparişi ver".
    public interface IOrderService
    {
        Task<PlaceOrderResult> PlaceOrderAsync(OrderRequest request);
    }
}
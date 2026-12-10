using CafeFlow.Business.Models;
using CafeFlow.Business.Patterns.ChainOfResponsibility;

namespace CafeFlow.Business.Services
{
    // Controller'ın tek bildiği şey: "bu siparişi doğrula".
    // Zincirin hangi bekçilerden oluştuğu bu servisin içinde gizli.
    public interface IOrderValidationService
    {
        Task<ValidationResult> ValidateAsync(OrderRequest request);
    }
}
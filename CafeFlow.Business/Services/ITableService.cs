using CafeFlow.Entity.Entities;

namespace CafeFlow.Business.Services
{
    public interface ITableService
    {
        // QR kodundaki token'a göre aktif masayı bulur; yoksa ya da pasifse null döner.
        Task<CafeTable?> GetActiveByQrTokenAsync(string qrToken);
    }
}
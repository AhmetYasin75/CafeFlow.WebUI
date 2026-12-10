namespace CafeFlow.Business.Models
{
    // Sipariş verme işleminin sonucu: başarılı mı, değilse neden?
    public class PlaceOrderResult
    {
        public bool Success { get; private set; }

        // Başarısızsa müşteriye gösterilecek Türkçe hata mesajı
        public string? Error { get; private set; }

        // Başarılıysa oluşan siparişin kimliği ve müşteriye gösterilecek numarası
        public int OrderId { get; private set; }
        public string? OrderNumber { get; private set; }

        public static PlaceOrderResult Ok(int orderId, string orderNumber) =>
            new() { Success = true, OrderId = orderId, OrderNumber = orderNumber };

        public static PlaceOrderResult Fail(string error) =>
            new() { Success = false, Error = error };
    }
}
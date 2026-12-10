namespace CafeFlow.Entity.Enums
{
    // Siparişin yaşam döngüsü. State deseninde hangi durumdan
    // hangisine geçilebileceğini kontrol edeceğiz.
    public enum OrderStatus
    {
        Received = 1,   // Alındı
        Preparing = 2,  // Hazırlanıyor
        Ready = 3,      // Hazır
        Delivered = 4,  // Teslim Edildi
        Cancelled = 5   // İptal
    }
}
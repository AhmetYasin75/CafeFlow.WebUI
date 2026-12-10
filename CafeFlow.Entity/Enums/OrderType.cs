namespace CafeFlow.Entity.Enums
{
    // Siparişin hangi kanaldan verildiği.
    // Strategy deseninde bu değere göre farklı ücret kuralı çalışacak.
    public enum OrderType
    {
        Delivery = 1,  // Online teslimat (adres gerekir)
        Pickup = 2,    // Gel-Al (müşteri kafeden alır)
        DineIn = 3     // QR ile masadan sipariş (masa gerekir)
    }
}
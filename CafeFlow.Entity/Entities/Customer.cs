namespace CafeFlow.Entity.Entities
{
    // Customers tablosu: sipariş veren müşteriler.
    // Giriş/üyelik sistemi yok; müşteri sipariş sırasında bilgilerini girer.
    public class Customer
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        // Sipariş hazır olunca veya teslimatta ulaşmak için.
        public string Phone { get; set; } = string.Empty;

        // Zorunlu değil, o yüzden string? (null olabilir).
        public string? Email { get; set; }

        // Sadece "Teslimat" siparişinde dolu olur; gel-al ve masa siparişinde boş kalır.
        public string? Address { get; set; }

        // Bu müşterinin verdiği siparişler.
        public List<Order> Orders { get; set; } = new();

    }
}
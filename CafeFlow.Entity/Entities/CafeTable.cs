namespace CafeFlow.Entity.Entities
{
    // Tables tablosu: kafedeki fiziksel masalar.
    public class CafeTable
    {
        public int Id { get; set; }

        // Masa numarası (örn. 7). Siparişte "Masa 7" olarak gösterilecek.
        public int TableNumber { get; set; }

        // QR koddaki benzersiz kod (örn. "CF-T07-ROSE").
        // Müşteri QR'ı okutunca gelen bu kodu veritabanında arayıp
        // masayı doğrulayacağız. Benzersizliği DbContext'te ayarlayacağız.
        public string QrToken { get; set; } = string.Empty;

        // Pasif masadan sipariş alınmaz.
        public bool IsActive { get; set; } = true;

        // Bu masadan verilen siparişler.
        public List<Order> Orders { get; set; } = new();
    }
}
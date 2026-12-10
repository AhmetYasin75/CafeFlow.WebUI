namespace CafeFlow.Entity.Entities
{
    // Categories tablosunun C# karşılığı.
    // Her Category nesnesi tabloda bir satır olacak.
    public class Category
    {
        // Id: Primary Key (birincil anahtar). EF Core "Id" adını görünce
        // bunu otomatik olarak anahtar sütun kabul eder.
        public int Id { get; set; }

        // Kategori adı (örn. "Sıcak Kahveler"). Boş olmaması gerekir,
        // bu kuralı ileride DbContext ayarlarında belirteceğiz.
        public string Name { get; set; } = string.Empty;

        // Admin panelindeki aktif/pasif durumu.
        // Pasif kategori müşteri menüsünde görünmeyecek.
        public bool IsActive { get; set; } = true;

        // Menüde kategorilerin hangi sırada listeleneceği.
        public int DisplayOrder { get; set; }

        // Kaydın oluşturulma zamanı (admin listesinde "Oluşturulma" sütunu).
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Bu kategoriye ait ürünlerin listesi (ilişkinin diğer ucu).
        // Boş liste ile başlatıyoruz ki hiç null olmasın.
        public List<Product> Products { get; set; } = new();

    }
}
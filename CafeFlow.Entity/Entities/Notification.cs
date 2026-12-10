using CafeFlow.Entity.Enums;

namespace CafeFlow.Entity.Entities
{
    // Notifications tablosu: sistemin ürettiği bildirimler.
    public class Notification
    {
        public int Id { get; set; }

        // Bildirimin metni (örn. "CF-1042 siparişi hazırlanıyor").
        public string Message { get; set; } = string.Empty;

        // Kime gitti: mutfak, kasa veya müşteri.
        public NotificationTarget Target { get; set; }

        // Okundu mu? Yeni bildirim okunmamış başlar.
        public bool IsRead { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Hangi siparişle ilgili. Boş olabilir (siparişe bağlı olmayan bildirim).
        public int? OrderId { get; set; }
        public Order? Order { get; set; }
    }
}
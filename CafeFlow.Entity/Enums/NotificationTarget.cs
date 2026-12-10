namespace CafeFlow.Entity.Enums
{
    // Bildirimin kime gittiği. Observer deseninde her "gözlemci"
    // (mutfak, kasa, müşteri bildirimi) kendi hedefiyle kayıt atacak.
    public enum NotificationTarget
    {
        Kitchen = 1,   // Mutfak
        Cashier = 2,   // Kasa
        Customer = 3   // Müşteri bilgilendirmesi (simülasyon)
    }
}
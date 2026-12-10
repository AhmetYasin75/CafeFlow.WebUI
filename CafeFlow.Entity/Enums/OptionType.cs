namespace CafeFlow.Entity.Enums
{
    // Seçeneğin hangi gruba ait olduğunu belirler.
    // Enum: sabit bir değer listesi. Elle "Size" yazıp yazım hatası
    // yapmak yerine listeden seçiyoruz.
    public enum OptionType
    {
        Size = 1,   // Boyut (küçük, orta, büyük)
        Milk = 2,   // Süt çeşidi
        Shot = 3,   // Ekstra shot
        Syrup = 4,  // Şurup
        Extra = 5   // Diğer ekler (krema vb.)
    }
}
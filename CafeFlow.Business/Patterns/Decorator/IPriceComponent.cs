namespace CafeFlow.Business.Patterns.Decorator
{
    // DECORATOR deseni: Ortak sözleşme (Component).
    // Hem temel ürün fiyatı hem de ona eklenen her sarmalayıcı (shot, süt...)
    // bu sözleşmeye uyar; böylece birbirinin içine geçebilirler.
    public interface IPriceComponent
    {
        // Şu ana kadarki toplam birim fiyat
        decimal GetPrice();

        // Sepette gösterilecek açıklama (örn. "Latte, Büyük Boy, Yulaf Sütü")
        string GetDescription();
    }
}
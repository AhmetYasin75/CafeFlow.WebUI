namespace CafeFlow.Business.Patterns.Strategy
{
    // STRATEGY deseni: Ortak sözleşme.
    // Her sipariş kanalının (teslimat, gel-al, masa) ücret kuralı bu sözleşmeye uyar.
    public interface IDeliveryFeeStrategy
    {
        // Ara toplama (indirim düşülmüş) bakarak ödenecek hizmet ücretini döndürür.
        decimal CalculateFee(decimal subtotal);
    }
}
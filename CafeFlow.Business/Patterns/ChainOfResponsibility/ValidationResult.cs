namespace CafeFlow.Business.Patterns.ChainOfResponsibility
{
    // Bir doğrulama adımının sonucu: geçti mi, geçmediyse neden?
    public class ValidationResult
    {
        public bool IsValid { get; private set; }

        // Geçmediyse müşteriye gösterilecek Türkçe hata mesajı
        public string? Error { get; private set; }

        public static ValidationResult Ok() => new() { IsValid = true };

        public static ValidationResult Fail(string error) => new() { IsValid = false, Error = error };
    }
}
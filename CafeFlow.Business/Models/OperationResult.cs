namespace CafeFlow.Business.Models
{
    // Basit bir işlemin sonucu: başarılı mı, değilse neden?
    public class OperationResult
    {
        public bool Success { get; private set; }

        // Başarısızsa kullanıcıya gösterilecek Türkçe hata mesajı
        public string? Error { get; private set; }

        public static OperationResult Ok() => new() { Success = true };

        public static OperationResult Fail(string error) => new() { Success = false, Error = error };
    }
}
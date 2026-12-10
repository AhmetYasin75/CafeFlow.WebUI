using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace CafeFlow.WebUI.Models
{
    // Sipariş formunun modeli: müşterinin girdiği bilgiler.
    // Basit kurallar DataAnnotations ile burada; sipariş türüne bağlı kurallar
    // (teslimatta adres şart, masada QR şart gibi) Chain of Responsibility'de olacak.
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Ad soyad zorunlu.")]
        [StringLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olabilir.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon zorunlu.")]
        [StringLength(20, ErrorMessage = "Telefon en fazla 20 karakter olabilir.")]
        [Phone(ErrorMessage = "Geçerli bir telefon numarası gir.")]
        public string Phone { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Geçerli bir e-posta gir.")]
        public string? Email { get; set; }

        // Sadece teslimat siparişinde gerekir; zorunluluğu zincirde kontrol edeceğiz.
        [StringLength(300, ErrorMessage = "Adres en fazla 300 karakter olabilir.")]
        public string? Address { get; set; }

        [StringLength(500, ErrorMessage = "Not en fazla 500 karakter olabilir.")]
        public string? Note { get; set; }

        // Sayfada sağdaki sipariş özetini göstermek için.
        // BindNever: formdan gelen veriyle doldurulmasın, sunucu kendisi doldurur.
        [BindNever]
        public CartViewModel Cart { get; set; } = new();
    }
}
using System.ComponentModel.DataAnnotations;

namespace CafeFlow.WebUI.Models
{
    // Kategori ekleme/düzenleme formunun taşıdığı veri.
    // Entity'den ayrı tutuyoruz: form sadece ihtiyacı olan alanları görür.
    public class CategoryFormViewModel
    {
        // Düzenleme sırasında hangi kategorinin güncelleneceğini bilmek için.
        // Yeni kategoride 0 kalır.
        public int Id { get; set; }

        // [Required]: boş bırakılamaz. ErrorMessage: kullanıcıya gösterilecek mesaj.
        // [StringLength]: en fazla 60 karakter.
        [Required(ErrorMessage = "Kategori adı zorunludur.")]
        [StringLength(60, ErrorMessage = "Kategori adı en fazla 60 karakter olabilir.")]
        [Display(Name = "Kategori Adı")]
        public string Name { get; set; } = string.Empty;

        // [Range]: sadece 1 ile 999 arasında sayı kabul edilir.
        [Range(1, 999, ErrorMessage = "Sıra numarası 1 ile 999 arasında olmalıdır.")]
        [Display(Name = "Gösterim Sırası")]
        public int DisplayOrder { get; set; } = 1;

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;
    }
}
using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Web.Models.ViewModels;

public class VeterinerFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ad soyad zorunludur.")]
    [StringLength(120, ErrorMessage = "En fazla 120 karakter olabilir.")]
    [Display(Name = "Ad Soyad")]
    public string AdSoyad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
    [StringLength(200, ErrorMessage = "En fazla 200 karakter olabilir.")]
    [Display(Name = "Uzmanlık Alanı")]
    public string UzmanlikAlani { get; set; } = string.Empty;

    [Required(ErrorMessage = "Klinik seçimi zorunludur.")]
    [Display(Name = "Klinik")]
    public int KlinikId { get; set; }

    [Display(Name = "Verebildiği Hizmetler")]
    public List<int> SeciliHizmetIdleri { get; set; } = new();

    // Sadece yeni veteriner eklerken sisteme giriş hesabı açmak için (isteğe bağlı)
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    [Display(Name = "Giriş E-postası (İsteğe Bağlı)")]
    public string? Email { get; set; }

    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Şifre en az 3 karakter olmalıdır.")]
    [Display(Name = "Giriş Şifresi (İsteğe Bağlı)")]
    public string? Sifre { get; set; }
}
using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Web.Models.ViewModels;

public class AsiKaydiFormViewModel
{
    public int Id { get; set; }

    public int EvcilHayvanId { get; set; }

    [Required(ErrorMessage = "Aşı adı zorunludur.")]
    [StringLength(120, ErrorMessage = "En fazla 120 karakter olabilir.")]
    [Display(Name = "Aşı Adı")]
    public string AsiAdi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yapıldığı tarih zorunludur.")]
    [Display(Name = "Yapıldığı Tarih")]
    public DateOnly YapildigiTarih { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Display(Name = "Sonraki Doz Tarihi (İsteğe Bağlı)")]
    public DateOnly? SonrakiDozTarihi { get; set; }
}
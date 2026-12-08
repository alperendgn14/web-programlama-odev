using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Web.Models.Entities;

public class Veteriner
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    [Display(Name = "Ad Soyad")]
    public string AdSoyad { get; set; } = string.Empty;

    [Required, StringLength(200)]
    [Display(Name = "Uzmanlık Alanı")]
    public string UzmanlikAlani { get; set; } = string.Empty;

    public int KlinikId { get; set; }
    public Klinik Klinik { get; set; } = null!;

    // Veterinerin kendi hesabıyla giriş yapıp randevularını yönetmesi için
    public string? KullaniciId { get; set; }
    public UygulamaKullanicisi? Kullanici { get; set; }

    public ICollection<Hizmet> Hizmetler { get; set; } = new List<Hizmet>();
    public ICollection<VeterinerMusaitlik> Musaitlikler { get; set; } = new List<VeterinerMusaitlik>();
    public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
}
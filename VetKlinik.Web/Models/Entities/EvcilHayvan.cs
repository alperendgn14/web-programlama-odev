using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Web.Models.Entities;

public class EvcilHayvan
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Ad")]
    public string Ad { get; set; } = string.Empty;

    [Required, StringLength(60)]
    [Display(Name = "Tür")]
    public string Tur { get; set; } = string.Empty; // Kedi, Köpek vb.

    [Required, StringLength(80)]
    [Display(Name = "Irk")]
    public string Irk { get; set; } = string.Empty; // Tekir, Golden vb.

    [Display(Name = "Doğum Tarihi")]
    public DateOnly DogumTarihi { get; set; }

    [Range(0.1, 200)]
    [Display(Name = "Kilo (kg)")]
    public double Kilo { get; set; }

    [StringLength(300)]
    [Display(Name = "Fotoğraf")]
    public string? FotografYolu { get; set; }

    [Required]
    public string SahipId { get; set; } = string.Empty;
    public UygulamaKullanicisi Sahip { get; set; } = null!;

    public ICollection<AsiKaydi> AsiKayitlari { get; set; } = new List<AsiKaydi>();
    public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
}
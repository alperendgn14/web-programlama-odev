using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VetKlinik.Web.Models.Entities;

public class Hizmet
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    [Display(Name = "Hizmet Adı")]
    public string Ad { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name ="Açıklama")]
    public string? Aciklama { get; set; }

    [Range(5,480)]
    [Display(Name ="Süre (Dk)")]
    public int SureDakika { get; set; }

    [Range(0,100000)]
    [Column(TypeName ="decimal(10,2)")]
    [Display(Name ="Ücret")]
    public decimal Ucret { get; set; }

    public int KlinikId { get; set; }
    public Klinik Klinik { get; set; } = null!;

    public ICollection<Veteriner> Veterinerler { get; set; } = new List<Veteriner>();
    public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
}
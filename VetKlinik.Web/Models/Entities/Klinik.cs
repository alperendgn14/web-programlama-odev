using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Web.Models.Entities;

public class Klinik
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    [Display(Name = "Klinik Adı")]
    public string Ad { get; set; } = string.Empty;

    [StringLength(300)]
    [Display(Name ="Adres")]
    public string? Adres { get; set; }

    [Phone, StringLength(20)]
    [Display(Name ="Telefon")]
    public string? Telefon { get; set; }

    [Display(Name = "Açılış Saati")]
    public TimeOnly AcilisSaati { get; set; } = new(9, 0);

    [Display(Name = "Kapanış Saati")]
    public TimeOnly KapanisSaati { get; set; } = new(18, 0);

    public ICollection<Hizmet> Hizmetler { get; set; } = new List<Hizmet>();
    public ICollection<Veteriner> Veterinerler { get; set; } = new List<Veteriner>();

}
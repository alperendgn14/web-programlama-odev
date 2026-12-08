using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Web.Models.Entities;

public class VeterinerMusaitlik
{
    public int Id { get; set; }

    public int VeterinerId { get; set; }
    public Veteriner Veteriner { get; set; } = null!;

    [Display(Name = "Gün")]
    public DayOfWeek HaftaninGunu { get; set; }

    [Display(Name = "Başlangıç Saati")]
    public TimeOnly BaslangicSaati { get; set; }

    [Display(Name = "Bitiş Saati")]
    public TimeOnly BitisSaati { get; set; }
}
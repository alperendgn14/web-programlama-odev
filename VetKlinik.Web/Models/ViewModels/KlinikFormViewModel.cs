using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Web.Models.ViewModels
{
    public class KlinikFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Klinik adı zorunludur.")]
        [StringLength(150, ErrorMessage = "En fazla 150 karakter olabilir.")]
        [Display(Name = "Klinik Adı")]
        public string Ad { get; set; } = string.Empty;

        [StringLength(300,ErrorMessage ="En fazla 300 karakter olabilir.")]
        [Display(Name ="Adres")]
        public string? Adres { get; set; }

        [Phone(ErrorMessage ="Geçerli bir telefon no. giriniz.")]
        [StringLength(20)]
        [Display(Name ="Telefon")]
        public string? Telefon { get; set; }

        [Required(ErrorMessage = "Açılış saati zorunludur.")]
        [Display(Name = "Açılış Saati")]
        public TimeOnly AcilisSaati { get; set; } = new(9, 0);

        [Required(ErrorMessage = "Kapanış saati zorunludur.")]
        [Display(Name = "Kapanış Saati")]
        public TimeOnly KapanisSaati { get; set; } = new(18, 0);



    }
}

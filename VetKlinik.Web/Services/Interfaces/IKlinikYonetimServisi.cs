using VetKlinik.Web.Models.Entities;
using VetKlinik.Web.Models.ViewModels;

namespace VetKlinik.Web.Services.Interfaces
{
    public interface IKlinikYonetimServisi
    {
        Task<AdminOzetViewModel> AdminOzetiniGetirAsync();

        //klinik crud işlemleri
        Task<List<Klinik>> TumKlinikleriGetirAsync();
        Task<Klinik?> KlinikGetirAsync(int id);
        Task<(bool Basarili, string? HataMesaji)> KlinikEkleAsync(KlinikFormViewModel model);
        Task<(bool Basarili, string? HataMesaji)> KlinikGuncelleAsync(KlinikFormViewModel model);
        Task<(bool Basarili, string? HataMesaji)> KlinikSilAsync(int id);

        //hizmet crud işlemleri
        Task<List<Hizmet>> TumHizmetleriGetirAsync(int? klinikId = null);
        Task<Hizmet?> HizmetGetirAsync(int id);
        Task<(bool Basarili, string? HataMesaji)> HizmetEkleAsync(HizmetFormViewModel model);
        Task<(bool Basarili, string? HataMesaji)> HizmetGuncelleAsync(HizmetFormViewModel model);
        Task<(bool Basarili, string? HataMesaji)> HizmetSilAsync(int id);

    }
}

using VetKlinik.Web.Models.Entities;
using VetKlinik.Web.Models.ViewModels;

namespace VetKlinik.Web.Services.Interfaces;

public interface IVeterinerServisi
{
    Task<List<Veteriner>> TumVeterinerleriGetirAsync(int? klinikId = null);
    Task<Veteriner?> VeterinerGetirAsync(int id);
    Task<(bool Basarili, string? HataMesaji)> VeterinerEkleAsync(VeterinerFormViewModel model);
    Task<(bool Basarili, string? HataMesaji)> VeterinerGuncelleAsync(VeterinerFormViewModel model);
    Task<(bool Basarili, string? HataMesaji)> VeterinerSilAsync(int id);

    Task<List<VeterinerMusaitlik>> MusaitlikleriGetirAsync(int veterinerId);
    Task<(bool Basarili, string? HataMesaji)> MusaitlikEkleAsync(MusaitlikFormViewModel model);
    Task<(bool Basarili, string? HataMesaji)> MusaitlikSilAsync(int musaitlikId);
}
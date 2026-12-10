using VetKlinik.Web.Models.Entities;
using VetKlinik.Web.Models.ViewModels;

namespace VetKlinik.Web.Services.Interfaces;

public interface IEvcilHayvanServisi
{
    Task<List<EvcilHayvan>> HayvanlariGetirAsync(string kullaniciId, bool yetkiliRolMu);
    Task<(bool Bulundu, bool Yetkili, EvcilHayvan? Kayit)> HayvanGetirAsync(int id, string kullaniciId, bool yetkiliRolMu);
    Task<(bool Basarili, string? HataMesaji)> HayvanEkleAsync(EvcilHayvanFormViewModel model, string sahipId);
    Task<(bool Basarili, bool Yetkisiz, string? HataMesaji)> HayvanGuncelleAsync(EvcilHayvanFormViewModel model, string kullaniciId, bool yetkiliRolMu);
    Task<(bool Basarili, bool Yetkisiz, string? HataMesaji)> HayvanSilAsync(int id, string kullaniciId, bool yetkiliRolMu);

    Task<(bool Bulundu, bool Yetkili, AsiKaydi? Kayit)> AsiGetirAsync(int asiId, string kullaniciId, bool yetkiliRolMu);
    Task<(bool Basarili, bool Yetkisiz, string? HataMesaji)> AsiEkleAsync(AsiKaydiFormViewModel model, string kullaniciId, bool yetkiliRolMu);
    Task<(bool Basarili, bool Yetkisiz, string? HataMesaji)> AsiGuncelleAsync(AsiKaydiFormViewModel model, string kullaniciId, bool yetkiliRolMu);
    Task<(bool Basarili, bool Yetkisiz, int? EvcilHayvanId, string? HataMesaji)> AsiSilAsync(int asiId, string kullaniciId, bool yetkiliRolMu);
}
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Web.Models.Sabitler;
using VetKlinik.Web.Models.ViewModels;
using VetKlinik.Web.Services.Interfaces;

namespace VetKlinik.Web.Controllers;

[Authorize]
public class EvcilHayvanController : Controller
{
    private readonly IEvcilHayvanServisi _hayvanServisi;

    public EvcilHayvanController(IEvcilHayvanServisi hayvanServisi)
    {
        _hayvanServisi = hayvanServisi;
    }

    private string KullaniciId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    private bool YetkiliRolMu => User.IsInRole(Roller.Admin) || User.IsInRole(Roller.Veteriner);

    public async Task<IActionResult> Index()
    {
        var hayvanlar = await _hayvanServisi.HayvanlariGetirAsync(KullaniciId, YetkiliRolMu);
        ViewBag.YetkiliRolMu = YetkiliRolMu;
        return View(hayvanlar);
    }

    public async Task<IActionResult> Detay(int id)
    {
        var (bulundu, yetkili, hayvan) = await _hayvanServisi.HayvanGetirAsync(id, KullaniciId, YetkiliRolMu);
        if (!bulundu)
            return NotFound();
        if (!yetkili)
            return Forbid();

        return View(hayvan);
    }

    [HttpGet]
    public IActionResult Ekle()
    {
        return View(new EvcilHayvanFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(EvcilHayvanFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var sonuc = await _hayvanServisi.HayvanEkleAsync(model, KullaniciId);
        if (!sonuc.Basarili)
        {
            ModelState.AddModelError(string.Empty, sonuc.HataMesaji ?? "Evcil hayvan eklenemedi.");
            return View(model);
        }

        TempData["Basari"] = "Evcil hayvan kaydı oluşturuldu.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var (bulundu, yetkili, hayvan) = await _hayvanServisi.HayvanGetirAsync(id, KullaniciId, YetkiliRolMu);
        if (!bulundu)
            return NotFound();
        if (!yetkili)
            return Forbid();

        var model = new EvcilHayvanFormViewModel
        {
            Id = hayvan!.Id,
            Ad = hayvan.Ad,
            Tur = hayvan.Tur,
            Irk = hayvan.Irk,
            DogumTarihi = hayvan.DogumTarihi,
            Kilo = hayvan.Kilo,
            MevcutFotografYolu = hayvan.FotografYolu
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(EvcilHayvanFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var (basarili, yetkisiz, hata) = await _hayvanServisi.HayvanGuncelleAsync(model, KullaniciId, YetkiliRolMu);
        if (yetkisiz)
            return Forbid();

        if (!basarili)
        {
            ModelState.AddModelError(string.Empty, hata ?? "Evcil hayvan güncellenemedi.");
            return View(model);
        }

        TempData["Basari"] = "Evcil hayvan bilgileri güncellendi.";
        return RedirectToAction(nameof(Detay), new { id = model.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        var (basarili, yetkisiz, hata) = await _hayvanServisi.HayvanSilAsync(id, KullaniciId, YetkiliRolMu);
        if (yetkisiz)
            return Forbid();

        if (!basarili)
            TempData["Hata"] = hata;
        else
            TempData["Basari"] = "Evcil hayvan silindi.";

        return RedirectToAction(nameof(Index));
    }
}
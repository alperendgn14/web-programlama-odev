using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Web.Models.Sabitler;
using VetKlinik.Web.Models.ViewModels;
using VetKlinik.Web.Services.Interfaces;

namespace VetKlinik.Web.Controllers;

[Authorize]
public class AsiController : Controller
{
    private readonly IEvcilHayvanServisi _hayvanServisi;

    public AsiController(IEvcilHayvanServisi hayvanServisi)
    {
        _hayvanServisi = hayvanServisi;
    }

    private string KullaniciId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    private bool YetkiliRolMu => User.IsInRole(Roller.Admin) || User.IsInRole(Roller.Veteriner);

    [HttpGet]
    public async Task<IActionResult> Ekle(int evcilHayvanId)
    {
        var (bulundu, yetkili, hayvan) = await _hayvanServisi.HayvanGetirAsync(evcilHayvanId, KullaniciId, YetkiliRolMu);
        if (!bulundu)
            return NotFound();
        if (!yetkili)
            return Forbid();

        ViewBag.HayvanAdi = hayvan!.Ad;
        return View(new AsiKaydiFormViewModel { EvcilHayvanId = evcilHayvanId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(AsiKaydiFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var (_, _, hayvan) = await _hayvanServisi.HayvanGetirAsync(model.EvcilHayvanId, KullaniciId, YetkiliRolMu);
            ViewBag.HayvanAdi = hayvan?.Ad;
            return View(model);
        }

        var (basarili, yetkisiz, hata) = await _hayvanServisi.AsiEkleAsync(model, KullaniciId, YetkiliRolMu);
        if (yetkisiz)
            return Forbid();

        if (!basarili)
        {
            ModelState.AddModelError(string.Empty, hata ?? "Aşı kaydı eklenemedi.");
            return View(model);
        }

        TempData["Basari"] = "Aşı kaydı eklendi.";
        return RedirectToAction("Detay", "EvcilHayvan", new { id = model.EvcilHayvanId });
    }

    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var (bulundu, yetkili, asi) = await _hayvanServisi.AsiGetirAsync(id, KullaniciId, YetkiliRolMu);
        if (!bulundu)
            return NotFound();
        if (!yetkili)
            return Forbid();

        ViewBag.HayvanAdi = asi!.EvcilHayvan.Ad;
        var model = new AsiKaydiFormViewModel
        {
            Id = asi.Id,
            EvcilHayvanId = asi.EvcilHayvanId,
            AsiAdi = asi.AsiAdi,
            YapildigiTarih = asi.YapildigiTarih,
            SonrakiDozTarihi = asi.SonrakiDozTarihi
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(AsiKaydiFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var (basarili, yetkisiz, hata) = await _hayvanServisi.AsiGuncelleAsync(model, KullaniciId, YetkiliRolMu);
        if (yetkisiz)
            return Forbid();

        if (!basarili)
        {
            ModelState.AddModelError(string.Empty, hata ?? "Aşı kaydı güncellenemedi.");
            return View(model);
        }

        TempData["Basari"] = "Aşı kaydı güncellendi.";
        return RedirectToAction("Detay", "EvcilHayvan", new { id = model.EvcilHayvanId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        var (basarili, yetkisiz, evcilHayvanId, hata) = await _hayvanServisi.AsiSilAsync(id, KullaniciId, YetkiliRolMu);
        if (yetkisiz)
            return Forbid();

        if (!basarili)
        {
            TempData["Hata"] = hata;
            return RedirectToAction("Index", "EvcilHayvan");
        }

        TempData["Basari"] = "Aşı kaydı silindi.";
        return RedirectToAction("Detay", "EvcilHayvan", new { id = evcilHayvanId });
    }
}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using VetKlinik.Web.Models.Sabitler;
using VetKlinik.Web.Models.ViewModels;
using VetKlinik.Web.Services.Interfaces;

namespace VetKlinik.Web.Controllers;

[Authorize(Roles = Roller.Admin)]
public class HizmetController : Controller
{
    private readonly IKlinikYonetimServisi _klinikServisi;

    public HizmetController(IKlinikYonetimServisi klinikServisi)
    {
        _klinikServisi = klinikServisi;
    }

    public async Task<IActionResult> Index()
    {
        var hizmetler = await _klinikServisi.TumHizmetleriGetirAsync();
        return View(hizmetler);
    }

    [HttpGet]
    public async Task<IActionResult> Ekle()
    {
        await KlinikleriYukleAsync();
        return View(new HizmetFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(HizmetFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await KlinikleriYukleAsync(model.KlinikId);
            return View(model);
        }

        var sonuc = await _klinikServisi.HizmetEkleAsync(model);
        if (!sonuc.Basarili)
        {
            ModelState.AddModelError(string.Empty, sonuc.HataMesaji ?? "Hizmet eklenemedi.");
            await KlinikleriYukleAsync(model.KlinikId);
            return View(model);
        }

        TempData["Basari"] = "Hizmet başarıyla eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var hizmet = await _klinikServisi.HizmetGetirAsync(id);
        if (hizmet is null)
            return NotFound();

        var model = new HizmetFormViewModel
        {
            Id = hizmet.Id,
            Ad = hizmet.Ad,
            Aciklama = hizmet.Aciklama,
            SureDakika = hizmet.SureDakika,
            Ucret = hizmet.Ucret,
            KlinikId = hizmet.KlinikId
        };

        await KlinikleriYukleAsync(model.KlinikId);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(HizmetFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await KlinikleriYukleAsync(model.KlinikId);
            return View(model);
        }

        var sonuc = await _klinikServisi.HizmetGuncelleAsync(model);
        if (!sonuc.Basarili)
        {
            ModelState.AddModelError(string.Empty, sonuc.HataMesaji ?? "Hizmet güncellenemedi.");
            await KlinikleriYukleAsync(model.KlinikId);
            return View(model);
        }

        TempData["Basari"] = "Hizmet güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        var sonuc = await _klinikServisi.HizmetSilAsync(id);
        if (!sonuc.Basarili)
            TempData["Hata"] = sonuc.HataMesaji;
        else
            TempData["Basari"] = "Hizmet silindi.";

        return RedirectToAction(nameof(Index));
    }

    private async Task KlinikleriYukleAsync(int? seciliKlinikId = null)
    {
        var klinikler = await _klinikServisi.TumKlinikleriGetirAsync();
        ViewBag.Klinikler = new SelectList(klinikler, "Id", "Ad", seciliKlinikId);
    }
}
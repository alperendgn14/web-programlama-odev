using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Web.Models.Sabitler;
using VetKlinik.Web.Models.ViewModels;
using VetKlinik.Web.Services.Interfaces;

namespace VetKlinik.Web.Controllers;

[Authorize(Roles = Roller.Admin)]
public class KlinikController : Controller
{
    private readonly IKlinikYonetimServisi _klinikServisi;

    public KlinikController(IKlinikYonetimServisi klinikServisi)
    {
        _klinikServisi = klinikServisi;
    }

    public async Task<IActionResult> Index()
    {
        var klinikler = await _klinikServisi.TumKlinikleriGetirAsync();
        return View(klinikler);
    }

    [HttpGet]
    public IActionResult Ekle()
    {
        return View(new KlinikFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(KlinikFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var sonuc = await _klinikServisi.KlinikEkleAsync(model);
        if (!sonuc.Basarili)
        {
            ModelState.AddModelError(string.Empty, sonuc.HataMesaji ?? "Klinik eklenemedi.");
            return View(model);
        }

        TempData["Basari"] = "Klinik başarıyla eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var klinik = await _klinikServisi.KlinikGetirAsync(id);
        if (klinik is null)
            return NotFound();

        var model = new KlinikFormViewModel
        {
            Id = klinik.Id,
            Ad = klinik.Ad,
            Adres = klinik.Adres,
            Telefon = klinik.Telefon,
            AcilisSaati = klinik.AcilisSaati,
            KapanisSaati = klinik.KapanisSaati
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(KlinikFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var sonuc = await _klinikServisi.KlinikGuncelleAsync(model);
        if (!sonuc.Basarili)
        {
            ModelState.AddModelError(string.Empty, sonuc.HataMesaji ?? "Klinik güncellenemedi.");
            return View(model);
        }

        TempData["Basari"] = "Klinik bilgileri güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        var sonuc = await _klinikServisi.KlinikSilAsync(id);
        if (!sonuc.Basarili)
            TempData["Hata"] = sonuc.HataMesaji;
        else
            TempData["Basari"] = "Klinik silindi.";

        return RedirectToAction(nameof(Index));
    }
}
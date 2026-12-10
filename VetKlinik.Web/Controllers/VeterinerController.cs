using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using VetKlinik.Web.Models.Sabitler;
using VetKlinik.Web.Models.ViewModels;
using VetKlinik.Web.Services.Interfaces;

namespace VetKlinik.Web.Controllers;

[Authorize(Roles =Roller.Admin)]
public class VeterinerController : Controller
{
    private readonly IVeterinerServisi _veterinerServisi;
    private readonly IKlinikYonetimServisi _klinikServisi;

    public VeterinerController(
        IVeterinerServisi veterinerServisi,
        IKlinikYonetimServisi klinikServisi)
    {
        _veterinerServisi = veterinerServisi;
        _klinikServisi = klinikServisi;
    }

    public async Task<IActionResult> Index()
    {
        var veterinerler = await _veterinerServisi.TumVeterinerleriGetirAsync();
        return View(veterinerler);
    }

    [HttpGet]
    public async Task<IActionResult> Ekle()
    {
        await FormVerileriniYukleAsync();
        return View(new VeterinerFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(VeterinerFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await FormVerileriniYukleAsync(model.KlinikId);
            return View(model);
        }

        var sonuc = await _veterinerServisi.VeterinerEkleAsync(model);
        if (!sonuc.Basarili)
        {
            ModelState.AddModelError(string.Empty, sonuc.HataMesaji ?? "Veteriner eklenemedi.");
            return View(model);
        }

        TempData["Basari"] = "Veteriner hekim başarıyla eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var veteriner = await _veterinerServisi.VeterinerGetirAsync(id);
        if (veteriner is null)
            return NotFound();

        var model = new VeterinerFormViewModel
        {
            Id = veteriner.Id,
            AdSoyad = veteriner.AdSoyad,
            UzmanlikAlani = veteriner.UzmanlikAlani,
            KlinikId = veteriner.KlinikId,
            SeciliHizmetIdleri = veteriner.Hizmetler.Select(h => h.Id).ToList(),
        };

        await FormVerileriniYukleAsync(model.KlinikId);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(VeterinerFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await FormVerileriniYukleAsync(model.KlinikId);
            return View(model);
        }

        var sonuc = await _veterinerServisi.VeterinerGuncelleAsync(model);
        if (!sonuc.Basarili)
        {
            ModelState.AddModelError(string.Empty, sonuc.HataMesaji ?? "Veteriner güncellenemedi.");
            await FormVerileriniYukleAsync(model.KlinikId);
            return View(model);
        }

        TempData["Basari"] = "Veteriner hekim bilgileri güncellendi.";
        return RedirectToAction(nameof(Index));
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        var sonuc = await _veterinerServisi.VeterinerSilAsync(id);
        if (!sonuc.Basarili)
            TempData["Hata"] = sonuc.HataMesaji;
        else
            TempData["Basari"] = "Veteriner hekim silindi.";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Musaitlikler(int id)
    {
        var veteriner = await _veterinerServisi.VeterinerGetirAsync(id);
        if (veteriner is null)
            return NotFound();

        ViewBag.Veteriner = veteriner;
        ViewBag.MusaitlikListesi = await _veterinerServisi.MusaitlikleriGetirAsync(id);

        return View(new MusaitlikFormViewModel { VeterinerId = id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MusaitlikEkle(MusaitlikFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Hata"] = "Lütfen geçerli gün ve saat bilgileri giriniz.";
            return RedirectToAction(nameof(Musaitlikler), new { id = model.VeterinerId });
        }

        var sonuc = await _veterinerServisi.MusaitlikEkleAsync(model);
        if (!sonuc.Basarili)
            TempData["Hata"] = sonuc.HataMesaji;
        else
            TempData["Basari"] = "Müsaitlik saati eklendi.";

        return RedirectToAction(nameof(Musaitlikler), new { id = model.VeterinerId });
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MusaitlikSil(int id, int veterinerId)
    {
        var sonuc = await _veterinerServisi.MusaitlikSilAsync(id);
        if (!sonuc.Basarili)
            TempData["Hata"] = sonuc.HataMesaji;
        else
            TempData["Basari"] = "Müsaitlik kaydı silindi.";

        return RedirectToAction(nameof(Musaitlikler), new { id = veterinerId });
    }

    private async Task FormVerileriniYukleAsync(int?seciliKlinikId = null)
    {
        var klinikler = await _klinikServisi.TumKlinikleriGetirAsync();
        ViewBag.Klinikler = new SelectList(klinikler, "Id", "Ad", seciliKlinikId);
        ViewBag.TumHizmetler = await _klinikServisi.TumHizmetleriGetirAsync();
    }




}

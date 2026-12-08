using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Web.Models.Entities;
using VetKlinik.Web.Models.Sabitler;
using VetKlinik.Web.Models.ViewModels;

namespace VetKlinik.Web.Controllers;

public class HesapController : Controller
{
    private readonly UserManager<UygulamaKullanicisi> _userManager;
    private readonly SignInManager<UygulamaKullanicisi> _signInManager;

    public HesapController(
        UserManager<UygulamaKullanicisi> userManager,
        SignInManager<UygulamaKullanicisi> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [HttpGet]
    public IActionResult GirisYap(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GirisYap(GirisYapViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid)
            return View(model);

        var sonuc = await _signInManager.PasswordSignInAsync(
            model.Email, model.Sifre, model.BeniHatirla, lockoutOnFailure: false);

        if (sonuc.Succeeded)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        ModelState.AddModelError(string.Empty, "E-posta veya şifre hatalı.");
        return View(model);
    }

    [HttpGet]
    public IActionResult KayitOl()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> KayitOl(KayitOlViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var kullanici = new UygulamaKullanicisi
        {
            UserName = model.Email,
            Email = model.Email,
            AdSoyad = model.AdSoyad,
            EmailConfirmed = true
        };

        var sonuc = await _userManager.CreateAsync(kullanici, model.Sifre);
        if (sonuc.Succeeded)
        {
            await _userManager.AddToRoleAsync(kullanici, Roller.Uye);
            await _signInManager.SignInAsync(kullanici, isPersistent: false);
            return RedirectToAction("Index", "Home");
        }

        foreach (var hata in sonuc.Errors)
        {
            ModelState.AddModelError(string.Empty, hata.Description);
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CikisYap()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult ErisimEngellendi()
    {
        return View();
    }
}
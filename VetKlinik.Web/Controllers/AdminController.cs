using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Web.Models.Sabitler;
using VetKlinik.Web.Services.Interfaces;

namespace VetKlinik.Web.Controllers;

[Authorize(Roles = Roller.Admin)]
public class AdminController : Controller
{
    private readonly IKlinikYonetimServisi _klinikServisi;

    public AdminController(IKlinikYonetimServisi klinikServisi)
    {
        _klinikServisi = klinikServisi;
    }

    public async Task<IActionResult> Index()
    {
        var ozet = await _klinikServisi.AdminOzetiniGetirAsync();
        return View(ozet);
    }
}
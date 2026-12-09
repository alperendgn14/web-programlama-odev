using Microsoft.EntityFrameworkCore;
using VetKlinik.Web.Data;
using VetKlinik.Web.Models.Entities;
using VetKlinik.Web.Models.Enums;
using VetKlinik.Web.Models.ViewModels;
using VetKlinik.Web.Services.Interfaces;

namespace VetKlinik.Web.Services.Implementations;

public class KlinikYonetimServisi : IKlinikYonetimServisi
{
    private readonly ApplicationDbContext _context;

    public KlinikYonetimServisi(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<AdminOzetViewModel> AdminOzetiniGetirAsync()
    {
        return new AdminOzetViewModel
        {
            KlinikSayisi = await _context.Klinikler.CountAsync(),
            HizmetSayisi = await _context.Hizmetler.CountAsync(),
            VeterinerSayisi = await _context.Veterinerler.CountAsync(),
            EvcilHayvanSayisi = await _context.EvcilHayvanlar.CountAsync(),
            BekleyenRandevuSayisi = await _context.Randevular.CountAsync(r => r.Durum == RandevuDurumu.Bekliyor)
        };
    }

    public async Task<List<Klinik>> TumKlinikleriGetirAsync()
    {
        return await _context.Klinikler
            .AsNoTracking()
            .OrderBy(k => k.Ad)
            .ToListAsync();
    }

    public async Task<Klinik?> KlinikGetirAsync(int id)
    {
        return await _context.Klinikler
            .AsNoTracking()
            .FirstOrDefaultAsync(k => k.Id == id);
    }

    public async Task<(bool Basarili, string? HataMesaji)> KlinikEkleAsync(KlinikFormViewModel model)
    {
        if (model.KapanisSaati <= model.AcilisSaati)
            return (false, "Kapanış saati açılış saatinden önce olmalıdır.");

        var klinik = new Klinik
        {
            Ad = model.Ad.Trim(),
            Adres = model.Adres?.Trim(),
            Telefon = model.Telefon?.Trim(),
            AcilisSaati = model.AcilisSaati,
            KapanisSaati = model.KapanisSaati
        };

        _context.Klinikler.Add(klinik);
        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Basarili, string? HataMesaji)> KlinikGuncelleAsync(KlinikFormViewModel model)
    {
        if (model.KapanisSaati <= model.AcilisSaati)
            return (false, "Kapanış saati açılış saatinden önce olmalıdır.");

        var klinik = await _context.Klinikler.FindAsync(model.Id);
        if (klinik is null)
            return (false, "Klinik bulunamadı.");

        klinik.Ad = model.Ad.Trim();
        klinik.Adres = model.Adres?.Trim();
        klinik.Telefon = model.Telefon?.Trim();
        klinik.AcilisSaati = model.AcilisSaati;
        klinik.KapanisSaati = model.KapanisSaati;

        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Basarili, string? HataMesaji)> KlinikSilAsync(int id)
    {
        var klinik = await _context.Klinikler.FindAsync(id);
        if (klinik is null)
            return (false, "Klinik bulunamadı.");

        var bagliKayitVarMi = await _context.Hizmetler.AnyAsync(h => h.KlinikId == id)
            || await _context.Veterinerler.AnyAsync(v => v.KlinikId == id);

        if (bagliKayitVarMi)
            return (false, "Bu kliniğe bağlı hizmet veya veteriner kayıtları olduğu için silinemez.");

        _context.Klinikler.Remove(klinik);
        await _context.SaveChangesAsync();
        return (true, null);
    }

    // hizmet
    public async Task<List<Hizmet>> TumHizmetleriGetirAsync(int? klinikId = null)
    {
        var sorgu = _context.Hizmetler
            .Include(h => h.Klinik)
            .AsNoTracking()
            .AsQueryable();

        if (klinikId.HasValue)
            sorgu = sorgu.Where(h => h.KlinikId == klinikId.Value);

        return await sorgu.OrderBy(h => h.Klinik.Ad).ThenBy(h => h.Ad).ToListAsync();
    }

    public async Task<Hizmet?> HizmetGetirAsync(int id)
    {
        return await _context.Hizmetler
            .Include(h => h.Klinik)
            .AsNoTracking()
            .FirstOrDefaultAsync(h => h.Id == id);
    }

    public async Task<(bool Basarili, string? HataMesaji)> HizmetEkleAsync(HizmetFormViewModel model)
    {
        var klinikVarMi = await _context.Klinikler.AnyAsync(k => k.Id == model.KlinikId);
        if (!klinikVarMi)
            return (false, "Seçilen klinik bulunamadı.");

        var hizmet = new Hizmet
        {
            Ad = model.Ad.Trim(),
            Aciklama = model.Aciklama?.Trim(),
            SureDakika = model.SureDakika,
            Ucret = model.Ucret,
            KlinikId = model.KlinikId
        };

        _context.Hizmetler.Add(hizmet);
        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Basarili, string? HataMesaji)> HizmetGuncelleAsync(HizmetFormViewModel model)
    {
        var hizmet = await _context.Hizmetler.FindAsync(model.Id);
        if (hizmet is null)
            return (false, "Hizmet bulunamadı.");

        var klinikVarMi = await _context.Klinikler.AnyAsync(k => k.Id == model.KlinikId);
        if (!klinikVarMi)
            return (false, "Seçilen klinik bulunamadı.");

        hizmet.Ad = model.Ad.Trim();
        hizmet.Aciklama = model.Aciklama?.Trim();
        hizmet.SureDakika = model.SureDakika;
        hizmet.Ucret = model.Ucret;
        hizmet.KlinikId = model.KlinikId;

        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Basarili, string? HataMesaji)> HizmetSilAsync(int id)
    {
        var hizmet = await _context.Hizmetler.FindAsync(id);
        if (hizmet is null)
            return (false, "Hizmet bulunamadı.");

        var randevuVarMi = await _context.Randevular.AnyAsync(r => r.HizmetId == id);
        if (randevuVarMi)
            return (false, "Bu hizmete bağlı randevular bulunduğu için silinemez.");

        _context.Hizmetler.Remove(hizmet);
        await _context.SaveChangesAsync();
        return (true, null);
    }


}


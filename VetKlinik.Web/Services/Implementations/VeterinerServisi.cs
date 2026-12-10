using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Web.Data;
using VetKlinik.Web.Models.Entities;
using VetKlinik.Web.Models.Sabitler;
using VetKlinik.Web.Models.ViewModels;
using VetKlinik.Web.Services.Interfaces;

namespace VetKlinik.Web.Services.Implementations;

public class VeterinerServisi : IVeterinerServisi
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<UygulamaKullanicisi> _userManager;

    public VeterinerServisi(
        ApplicationDbContext context,
        UserManager<UygulamaKullanicisi> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<List<Veteriner>> TumVeterinerleriGetirAsync(int? klinikId = null)
    {
        var sorgu = _context.Veterinerler
            .Include(v => v.Klinik)
            .Include(v => v.Hizmetler)
            .Include(v => v.Musaitlikler)
            .Include(v => v.Kullanici)
            .AsNoTracking()
            .AsQueryable();

        if (klinikId.HasValue)
            sorgu = sorgu.Where(v => v.KlinikId == klinikId.Value);

        return await sorgu.OrderBy(v => v.AdSoyad).ToListAsync();
    }

    public async Task<Veteriner?> VeterinerGetirAsync(int id)
    {
        return await _context.Veterinerler
            .Include(v => v.Klinik)
            .Include(v => v.Hizmetler)
            .Include(v => v.Musaitlikler)
            .Include(v => v.Kullanici)
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.Id == id);
    }

    public async Task<(bool Basarili, string? HataMesaji)> VeterinerEkleAsync(VeterinerFormViewModel model)
    {
        var klinikVarMi = await _context.Klinikler.AnyAsync(k => k.Id == model.KlinikId);
        if (!klinikVarMi)
            return (false, "Seçilen klinik bulunamadı.");

        string? olusturulanKullaniciId = null;

        // E-posta veya şifre girildiyse Veteriner rolünde giriş hesabı aç
        if (!string.IsNullOrWhiteSpace(model.Email) || !string.IsNullOrWhiteSpace(model.Sifre))
        {
            if (string.IsNullOrWhiteSpace(model.Email) || string.IsNullOrWhiteSpace(model.Sifre))
                return (false, "Giriş hesabı oluşturmak için hem e-posta hem şifre girilmelidir.");

            var mevcutKullanici = await _userManager.FindByEmailAsync(model.Email.Trim());
            if (mevcutKullanici is not null)
                return (false, "Bu e-posta adresi zaten sistemde kayıtlı.");

            var yeniKullanici = new UygulamaKullanicisi
            {
                UserName = model.Email.Trim(),
                Email = model.Email.Trim(),
                AdSoyad = model.AdSoyad.Trim(),
                EmailConfirmed = true
            };

            var kullaniciSonuc = await _userManager.CreateAsync(yeniKullanici, model.Sifre);
            if (!kullaniciSonuc.Succeeded)
            {
                var hatalar = string.Join(" ", kullaniciSonuc.Errors.Select(e => e.Description));
                return (false, $"Kullanıcı hesabı oluşturulamadı: {hatalar}");
            }

            await _userManager.AddToRoleAsync(yeniKullanici, Roller.Veteriner);
            olusturulanKullaniciId = yeniKullanici.Id;
        }

        // Seçilen hizmetleri veritabanından çekip çoktan-çoğa ilişkiye bağla
        var seciliHizmetler = await _context.Hizmetler
            .Where(h => model.SeciliHizmetIdleri.Contains(h.Id) && h.KlinikId == model.KlinikId)
            .ToListAsync();

        var veteriner = new Veteriner
        {
            AdSoyad = model.AdSoyad.Trim(),
            UzmanlikAlani = model.UzmanlikAlani.Trim(),
            KlinikId = model.KlinikId,
            KullaniciId = olusturulanKullaniciId,
            Hizmetler = seciliHizmetler
        };

        _context.Veterinerler.Add(veteriner);
        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Basarili, string? HataMesaji)> VeterinerGuncelleAsync(VeterinerFormViewModel model)
    {
        var veteriner = await _context.Veterinerler
            .Include(v => v.Hizmetler)
            .FirstOrDefaultAsync(v => v.Id == model.Id);

        if (veteriner is null)
            return (false, "Veteriner hekim bulunamadı.");

        var klinikVarMi = await _context.Klinikler.AnyAsync(k => k.Id == model.KlinikId);
        if (!klinikVarMi)
            return (false, "Seçilen klinik bulunamadı.");

        var seciliHizmetler = await _context.Hizmetler
            .Where(h => model.SeciliHizmetIdleri.Contains(h.Id) && h.KlinikId == model.KlinikId)
            .ToListAsync();

        veteriner.AdSoyad = model.AdSoyad.Trim();
        veteriner.UzmanlikAlani = model.UzmanlikAlani.Trim();
        veteriner.KlinikId = model.KlinikId;

        // Mevcut hizmet ilişkilerini temizleyip yeni seçilenleri ata
        veteriner.Hizmetler.Clear();
        foreach (var hizmet in seciliHizmetler)
        {
            veteriner.Hizmetler.Add(hizmet);
        }

        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Basarili, string? HataMesaji)> VeterinerSilAsync(int id)
    {
        var veteriner = await _context.Veterinerler
            .Include(v => v.Musaitlikler)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (veteriner is null)
            return (false, "Veteriner hekim bulunamadı.");

        var randevuVarMi = await _context.Randevular.AnyAsync(r => r.VeterinerId == id);
        if (randevuVarMi)
            return (false, "Bu hekime ait randevu kayıtları olduğu için silinemez.");

        _context.VeterinerMusaitlikleri.RemoveRange(veteriner.Musaitlikler);
        _context.Veterinerler.Remove(veteriner);
        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<List<VeterinerMusaitlik>> MusaitlikleriGetirAsync(int veterinerId)
    {
        var liste = await _context.VeterinerMusaitlikleri
            .AsNoTracking()
            .Where(m => m.VeterinerId == veterinerId)
            .ToListAsync();

        // Pazartesi'den Pazar'a ve başlangıç saatine göre sırala
        return liste
            .OrderBy(m => m.HaftaninGunu == DayOfWeek.Sunday ? 7 : (int)m.HaftaninGunu)
            .ThenBy(m => m.BaslangicSaati)
            .ToList();
    }

    public async Task<(bool Basarili, string? HataMesaji)> MusaitlikEkleAsync(MusaitlikFormViewModel model)
    {
        if (model.BitisSaati <= model.BaslangicSaati)
            return (false, "Bitiş saati başlangıç saatinden sonra olmalıdır.");

        var veteriner = await _context.Veterinerler
            .Include(v => v.Klinik)
            .FirstOrDefaultAsync(v => v.Id == model.VeterinerId);

        if (veteriner is null)
            return (false, "Veteriner hekim bulunamadı.");

        // Klinik çalışma saatleri dışına taşma kontrolü
        if (model.BaslangicSaati < veteriner.Klinik.AcilisSaati || model.BitisSaati > veteriner.Klinik.KapanisSaati)
        {
            return (false, $"Müsaitlik saatleri klinik çalışma saatleri ({veteriner.Klinik.AcilisSaati:HH:mm} - {veteriner.Klinik.KapanisSaati:HH:mm}) içinde olmalıdır.");
        }

        // Aynı günde çakışan müsaitlik aralığı kontrolü
        var oGununMusaitlikleri = await _context.VeterinerMusaitlikleri
            .Where(m => m.VeterinerId == model.VeterinerId && m.HaftaninGunu == model.HaftaninGunu)
            .ToListAsync();

        var cakisiyorMu = oGununMusaitlikleri.Any(m =>
            m.BaslangicSaati < model.BitisSaati && model.BaslangicSaati < m.BitisSaati);

        if (cakisiyorMu)
            return (false, "Bu gün için mevcut bir müsaitlik dilimiyle çakışma var.");

        var musaitlik = new VeterinerMusaitlik
        {
            VeterinerId = model.VeterinerId,
            HaftaninGunu = model.HaftaninGunu,
            BaslangicSaati = model.BaslangicSaati,
            BitisSaati = model.BitisSaati
        };

        _context.VeterinerMusaitlikleri.Add(musaitlik);
        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Basarili, string? HataMesaji)> MusaitlikSilAsync(int musaitlikId)
    {
        var musaitlik = await _context.VeterinerMusaitlikleri.FindAsync(musaitlikId);
        if (musaitlik is null)
            return (false, "Müsaitlik kaydı bulunamadı.");

        _context.VeterinerMusaitlikleri.Remove(musaitlik);
        await _context.SaveChangesAsync();
        return (true, null);
    }
}
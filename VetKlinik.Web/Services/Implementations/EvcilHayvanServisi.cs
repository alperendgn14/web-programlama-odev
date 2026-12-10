using Microsoft.EntityFrameworkCore;
using VetKlinik.Web.Data;
using VetKlinik.Web.Models.Entities;
using VetKlinik.Web.Models.ViewModels;
using VetKlinik.Web.Services.Interfaces;

namespace VetKlinik.Web.Services.Implementations;

public class EvcilHayvanServisi : IEvcilHayvanServisi
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _env;

    private static readonly string[] IzinliUzantilar = { ".jpg", ".jpeg", ".png", ".webp" };
    private const long MaksimumDosyaBoyutu = 5 * 1024 * 1024; // 5mb

    public EvcilHayvanServisi(ApplicationDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    public async Task<List<EvcilHayvan>> HayvanlariGetirAsync(string kullaniciId, bool yetkiliRolMu)
    {
        var sorgu = _context.EvcilHayvanlar
            .Include(h => h.Sahip)
            .Include(h => h.AsiKayitlari)
            .AsNoTracking()
            .AsQueryable();

        // admin veya veteriner değilse sadece kendi hayvanlarını görsün.
        if (!yetkiliRolMu)
            sorgu = sorgu.Where(h => h.SahipId == kullaniciId);

        return await sorgu.OrderBy(h => h.Ad).ToListAsync();
    }

    public async Task<(bool Bulundu, bool Yetkili, EvcilHayvan? Kayit)> HayvanGetirAsync(
        int id, string kullaniciId, bool yetkiliRolMu)
    {
        var hayvan = await _context.EvcilHayvanlar
            .Include(h => h.Sahip)
            .Include(h => h.AsiKayitlari.OrderByDescending(a => a.YapildigiTarih))
            .Include(h => h.Randevular)
                .ThenInclude(r => r.Hizmet)
            .Include(h => h.Randevular)
                .ThenInclude(r => r.Veteriner)
            .AsNoTracking()
            .FirstOrDefaultAsync(h => h.Id == id);

        if (hayvan is null)
            return (false, true, null);

        // idor kontrolü, başkasının hayvanına erişemez.
        if (!yetkiliRolMu && hayvan.SahipId != kullaniciId)
            return (true, false, null);

        return (true, true, hayvan);
    }

    public async Task<(bool Basarili, string? HataMesaji)> HayvanEkleAsync(
        EvcilHayvanFormViewModel model, string sahipId)
    {
        if (model.DogumTarihi > DateOnly.FromDateTime(DateTime.Today))
            return (false, "Doğum tarihi bugünden ileri bir tarih olamaz.");

        var (fotoBasarili, fotoYolu, fotoHata) = await FotografKaydetAsync(model.Fotograf);
        if (!fotoBasarili)
            return (false, fotoHata);

        var hayvan = new EvcilHayvan
        {
            Ad = model.Ad.Trim(),
            Tur = model.Tur.Trim(),
            Irk = model.Irk.Trim(),
            DogumTarihi = model.DogumTarihi,
            Kilo = model.Kilo,
            FotografYolu = fotoYolu,
            SahipId = sahipId
        };

        _context.EvcilHayvanlar.Add(hayvan);
        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Basarili, bool Yetkisiz, string? HataMesaji)> HayvanGuncelleAsync(
        EvcilHayvanFormViewModel model, string kullaniciId, bool yetkiliRolMu)
    {
        if (model.DogumTarihi > DateOnly.FromDateTime(DateTime.Today))
            return (false, false, "Doğum tarihi bugünden ileri bir tarih olamaz.");

        var hayvan = await _context.EvcilHayvanlar.FindAsync(model.Id);
        if (hayvan is null)
            return (false, false, "Evcil hayvan bulunamadı.");

        if (!yetkiliRolMu && hayvan.SahipId != kullaniciId)
            return (false, true, "Bu kaydı düzenleme yetkiniz yok.");

        if (model.Fotograf is not null && model.Fotograf.Length > 0)
        {
            var (fotoBasarili, yeniFotoYolu, fotoHata) = await FotografKaydetAsync(model.Fotograf);
            if (!fotoBasarili)
                return (false, false, fotoHata);

            EskiFotografiSil(hayvan.FotografYolu);
            hayvan.FotografYolu = yeniFotoYolu;
        }

        hayvan.Ad = model.Ad.Trim();
        hayvan.Tur = model.Tur.Trim();
        hayvan.Irk = model.Irk.Trim();
        hayvan.DogumTarihi = model.DogumTarihi;
        hayvan.Kilo = model.Kilo;

        await _context.SaveChangesAsync();
        return (true, false, null);
    }

    public async Task<(bool Basarili, bool Yetkisiz, string? HataMesaji)> HayvanSilAsync(
        int id, string kullaniciId, bool yetkiliRolMu)
    {
        var hayvan = await _context.EvcilHayvanlar
            .Include(h => h.AsiKayitlari)
            .FirstOrDefaultAsync(h => h.Id == id);

        if (hayvan is null)
            return (false, false, "Evcil hayvan bulunamadı.");

        if (!yetkiliRolMu && hayvan.SahipId != kullaniciId)
            return (false, true, "Bu kaydı silme yetkiniz yok.");

        var randevuVarMi = await _context.Randevular.AnyAsync(r => r.EvcilHayvanId == id);
        if (randevuVarMi)
            return (false, false, "Bu evcil hayvana ait randevu kayıtları olduğu için silinemez.");

        EskiFotografiSil(hayvan.FotografYolu);
        _context.AsiKayitlari.RemoveRange(hayvan.AsiKayitlari);
        _context.EvcilHayvanlar.Remove(hayvan);
        await _context.SaveChangesAsync();
        return (true, false, null);
    }

    // aşı kayıtları

    public async Task<(bool Bulundu, bool Yetkili, AsiKaydi? Kayit)> AsiGetirAsync(
        int asiId, string kullaniciId, bool yetkiliRolMu)
    {
        var asi = await _context.AsiKayitlari
            .Include(a => a.EvcilHayvan)
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == asiId);

        if (asi is null)
            return (false, true, null);

        if (!yetkiliRolMu && asi.EvcilHayvan.SahipId != kullaniciId)
            return (true, false, null);

        return (true, true, asi);
    }

    public async Task<(bool Basarili, bool Yetkisiz, string? HataMesaji)> AsiEkleAsync(
        AsiKaydiFormViewModel model, string kullaniciId, bool yetkiliRolMu)
    {
        var hayvan = await _context.EvcilHayvanlar.FindAsync(model.EvcilHayvanId);
        if (hayvan is null)
            return (false, false, "Evcil hayvan bulunamadı.");

        if (!yetkiliRolMu && hayvan.SahipId != kullaniciId)
            return (false, true, "Bu hayvana aşı kaydı ekleme yetkiniz yok.");

        if (model.SonrakiDozTarihi.HasValue && model.SonrakiDozTarihi.Value < model.YapildigiTarih)
            return (false, false, "Sonraki doz tarihi, aşının yapıldığı tarihten önce olamaz.");

        var asi = new AsiKaydi
        {
            EvcilHayvanId = model.EvcilHayvanId,
            AsiAdi = model.AsiAdi.Trim(),
            YapildigiTarih = model.YapildigiTarih,
            SonrakiDozTarihi = model.SonrakiDozTarihi
        };

        _context.AsiKayitlari.Add(asi);
        await _context.SaveChangesAsync();
        return (true, false, null);
    }

    public async Task<(bool Basarili, bool Yetkisiz, string? HataMesaji)> AsiGuncelleAsync(
        AsiKaydiFormViewModel model, string kullaniciId, bool yetkiliRolMu)
    {
        var asi = await _context.AsiKayitlari
            .Include(a => a.EvcilHayvan)
            .FirstOrDefaultAsync(a => a.Id == model.Id);

        if (asi is null)
            return (false, false, "Aşı kaydı bulunamadı.");

        if (!yetkiliRolMu && asi.EvcilHayvan.SahipId != kullaniciId)
            return (false, true, "Bu aşı kaydını düzenleme yetkiniz yok.");

        if (model.SonrakiDozTarihi.HasValue && model.SonrakiDozTarihi.Value < model.YapildigiTarih)
            return (false, false, "Sonraki doz tarihi, aşının yapıldığı tarihten önce olamaz.");

        asi.AsiAdi = model.AsiAdi.Trim();
        asi.YapildigiTarih = model.YapildigiTarih;
        asi.SonrakiDozTarihi = model.SonrakiDozTarihi;

        await _context.SaveChangesAsync();
        return (true, false, null);
    }

    public async Task<(bool Basarili, bool Yetkisiz, int? EvcilHayvanId, string? HataMesaji)> AsiSilAsync(
        int asiId, string kullaniciId, bool yetkiliRolMu)
    {
        var asi = await _context.AsiKayitlari
            .Include(a => a.EvcilHayvan)
            .FirstOrDefaultAsync(a => a.Id == asiId);

        if (asi is null)
            return (false, false, null, "Aşı kaydı bulunamadı.");

        if (!yetkiliRolMu && asi.EvcilHayvan.SahipId != kullaniciId)
            return (false, true, null, "Bu aşı kaydını silme yetkiniz yok.");

        var hayvanId = asi.EvcilHayvanId;
        _context.AsiKayitlari.Remove(asi);
        await _context.SaveChangesAsync();
        return (true, false, hayvanId, null);
    }

    // fotoğraf için

    private async Task<(bool Basarili, string? Yol, string? HataMesaji)> FotografKaydetAsync(IFormFile? dosya)
    {
        if (dosya is null || dosya.Length == 0)
            return (true, null, null);

        if (dosya.Length > MaksimumDosyaBoyutu)
            return (false, null, "Fotoğraf boyutu en fazla 5 MB olabilir.");

        var uzanti = Path.GetExtension(dosya.FileName).ToLowerInvariant();
        if (!IzinliUzantilar.Contains(uzanti))
            return (false, null, "Yalnızca .jpg, .jpeg, .png veya .webp formatında fotoğraf yükleyebilirsiniz.");

        var klasor = Path.Combine(_env.WebRootPath, "uploads", "hayvanlar");
        Directory.CreateDirectory(klasor);

        var dosyaAdi = $"{Guid.NewGuid():N}{uzanti}";
        var tamYol = Path.Combine(klasor, dosyaAdi);

        await using var akis = new FileStream(tamYol, FileMode.Create);
        await dosya.CopyToAsync(akis);

        return (true, $"/uploads/hayvanlar/{dosyaAdi}", null);
    }

    private void EskiFotografiSil(string? fotografYolu)
    {
        if (string.IsNullOrWhiteSpace(fotografYolu))
            return;

        var dosyaAdi = Path.GetFileName(fotografYolu);
        var tamYol = Path.Combine(_env.WebRootPath, "uploads", "hayvanlar", dosyaAdi);
        if (File.Exists(tamYol))
            File.Delete(tamYol);
    }
}
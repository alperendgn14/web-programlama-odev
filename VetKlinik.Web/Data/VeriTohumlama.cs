using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Web.Models.Entities;
using VetKlinik.Web.Models.Sabitler;

namespace VetKlinik.Web.Data;

public static class VeriTohumlama
{
    public static async Task BaslatAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UygulamaKullanicisi>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        // bekleyen migration varsa uygula
        await context.Database.MigrateAsync();

        // rolleri oluştur
        string[] roller = { Roller.Admin, Roller.Veteriner, Roller.Uye };
        foreach (var rol in roller)
        {
            if (!await roleManager.RoleExistsAsync(rol))
            {
                await roleManager.CreateAsync(new IdentityRole(rol));
            }
        }

        // varsayılan Admin hesabı
        const string adminEmail = "b241200010@sakarya.edu.tr";
        if (await userManager.FindByEmailAsync(adminEmail) is null)
        {
            var admin = new UygulamaKullanicisi
            {
                UserName = adminEmail,
                Email = adminEmail,
                AdSoyad = "Sistem Yöneticisi",
                EmailConfirmed = true
            };

            var sonuc = await userManager.CreateAsync(admin, "sau");
            if (sonuc.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, Roller.Admin);
            }
        }

        // örnek klinik, hizmetler ve veteriner
        if (!await context.Klinikler.AnyAsync())
        {
            var klinik = new Klinik
            {
                Ad = "Sakarya Pati Veteriner Kliniği",
                Adres = "Serdivan, Sakarya",
                Telefon = "0264 000 00 00",
                AcilisSaati = new TimeOnly(9, 0),
                KapanisSaati = new TimeOnly(18, 0)
            };
            context.Klinikler.Add(klinik);
            await context.SaveChangesAsync();

            var hizmetler = new List<Hizmet>
            {
                new() { Ad = "Genel Muayene", Aciklama = "Detaylı fiziksel kontrol", SureDakika = 30, Ucret = 600, KlinikId = klinik.Id },
                new() { Ad = "Karma Aşı", Aciklama = "Yıllık koruyucu aşı uygulaması", SureDakika = 20, Ucret = 850, KlinikId = klinik.Id },
                new() { Ad = "Diş Temizliği", Aciklama = "Ultrasonik diş taşı temizliği", SureDakika = 45, Ucret = 1500, KlinikId = klinik.Id },
                new() { Ad = "Kısırlaştırma", Aciklama = "Cerrahi kısırlaştırma operasyonu", SureDakika = 90, Ucret = 4000, KlinikId = klinik.Id }
            };
            context.Hizmetler.AddRange(hizmetler);
            await context.SaveChangesAsync();

            // örnek veteriner kullanıcı hesabı
            const string vetEmail = "vet@vetklinik.com";
            var vetKullanici = await userManager.FindByEmailAsync(vetEmail);
            if (vetKullanici is null)
            {
                vetKullanici = new UygulamaKullanicisi
                {
                    UserName = vetEmail,
                    Email = vetEmail,
                    AdSoyad = "Dr. Ahmet Yılmaz",
                    EmailConfirmed = true
                };

                var vetSonuc = await userManager.CreateAsync(vetKullanici, "vet123");
                if (vetSonuc.Succeeded)
                {
                    await userManager.AddToRoleAsync(vetKullanici, Roller.Veteriner);
                }
            }

            var veteriner = new Veteriner
            {
                AdSoyad = "Dr. Ahmet Yılmaz",
                UzmanlikAlani = "Küçük Hayvan ve Cerrahi",
                KlinikId = klinik.Id,
                KullaniciId = vetKullanici.Id,
                Hizmetler = hizmetler
            };
            context.Veterinerler.Add(veteriner);
            await context.SaveChangesAsync();

            // hafta içi 09:00 - 17:00 örnek müsaitlik
            DayOfWeek[] haftaIci =
            {
                DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday,
                DayOfWeek.Thursday, DayOfWeek.Friday
            };

            foreach (var gun in haftaIci)
            {
                context.VeterinerMusaitlikleri.Add(new VeterinerMusaitlik
                {
                    VeterinerId = veteriner.Id,
                    HaftaninGunu = gun,
                    BaslangicSaati = new TimeOnly(9, 0),
                    BitisSaati = new TimeOnly(17, 0)
                });
            }

            await context.SaveChangesAsync();
        }
    }
}
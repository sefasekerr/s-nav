using Microsoft.AspNetCore.Mvc;
using sınav.Data;
using sınav.Models;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
namespace sınav.Controllers
{
    public class HesapController : Controller
    {
        SinavContext db;
        public HesapController(SinavContext context)
        {
            db = context;
        }   

        [HttpGet]
        public IActionResult Kayit()
        {
            return View();
        }
        private string SHA256Olustur(string sifre)
        {
            byte[] veri = Encoding.UTF8.GetBytes(sifre);
            byte[] hash = SHA256.HashData(veri);
            return Convert.ToHexString(hash);
        }

        private void MailGonder(string mail, int kod)
        {
            string gmail = "sefaseker92@gmail.com";
            string sifre = "csxc ogni duvw oqrl";
            var ayar = HttpContext.RequestServices.GetRequiredService<IConfiguration>();
            MailMessage mesaj = new MailMessage();
            mesaj.From = new MailAddress(gmail);
            mesaj.To.Add(mail);
            mesaj.Subject = "Doğrulama kodu";
            mesaj.Body = "Giriş kodunuz : " + kod;
            SmtpClient smtp = new SmtpClient();
            smtp.Host = "smtp.gmail.com";
            smtp.Port = 587;
            smtp.EnableSsl = true;
            smtp.Credentials = new NetworkCredential(gmail, sifre);
            smtp.Send(mesaj);

        }
        [HttpPost]
        public IActionResult KodKontrol(string kod1, string kod2, string kod3, string kod4, string kod5, string kod6)
        { 
            var kod = kod1 + kod2 + kod3 + kod4 + kod5 + kod6;
            int kodu_cevir = Convert.ToInt32(kod);
            int? kullanici_id = HttpContext.Session.GetInt32("GeciciId") ;
            var kontrol = db.Kullanicilar.FirstOrDefault(x => x.Id == kullanici_id && x.Kod == kodu_cevir);
            if (kontrol != null)
            {
                kontrol.Durum = true;
                kontrol.Kod = 0;
                db.SaveChanges();
                HttpContext.Session.SetString("Mail", kontrol.Email);
                return RedirectToAction("Index","Home");
            }
            else
            {

                TempData["ActiveView"] = "verify";
                return RedirectToAction("Kayit");
            }
        }
        [HttpPost]
        public IActionResult Kayit( string mail, string sifre)
        {
         // burada jayıt işlemlerini yptım boş mu ve şifre uzunlugunu kontrol etmeye çalıştım
            if (string.IsNullOrWhiteSpace(mail) || string.IsNullOrEmpty(sifre) || sifre.Length < 8)
            {
                ViewBag.Mesaj = "Lütfen tüm alanları doldurun ve şifreniz en az 8 karakter olmalıdır.";
                TempData["ActiveView"]="register";
                return View();
            }
            else
            {
                mail = mail.Trim().ToLowerInvariant();
                var varmi = db.Kullanicilar.Any(x => x.Email == mail);
                if (varmi)
                {
                    TempData["Mesaj"] = "Bu e-posta adresiyle bir kullanıcı zaten kayıtlı.";
                    TempData["ActiveView"] = "register";
                    return View();
                }
                else
                {
                    Kullanici kullanici = new Kullanici();
                    kullanici.Email = mail;
                    kullanici.SifreHash = SHA256Olustur(sifre);
                    kullanici.Durum = false;
                    kullanici.Kod = 0;
                    db.Kullanicilar.Add(kullanici);
                    db.SaveChanges();
                    TempData["Basari"] = "kayır başarılı";
                    return RedirectToAction("Kayit");
                }


            }
        }
        [HttpPost]
        public IActionResult giris(string mail, string sifre)
        {
            var pass = SHA256Olustur(sifre);
            mail = mail = mail.Trim().ToLowerInvariant();
            var kullanici = db.Kullanicilar.FirstOrDefault(x => x.Email == mail && x.SifreHash == pass);
            if (kullanici != null)
            {
                int kod = RandomNumberGenerator.GetInt32(100000, 999999);
                kullanici.Kod = kod;
                db.SaveChanges();
                MailGonder(mail, kod);
                HttpContext.Session.SetInt32("GeciciId", kullanici.Id);
                HttpContext.Session.SetInt32("kod", kullanici.Kod);
                HttpContext.Session.SetString("mail", kullanici.Email);
                TempData["Mail"] = kullanici.Email;
                TempData["ActiveView"] = "verify";
                return RedirectToAction("Kayit");
            }
            else
            {
                TempData["Mesaj"] = "Kullanıcı adı veya şifre hatalı.";
                TempData["ActiveView"] = "login";
                return RedirectToAction("Kayit");
            }


        }
    }
}

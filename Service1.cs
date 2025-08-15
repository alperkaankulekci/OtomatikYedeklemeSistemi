using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Security.Cryptography;
using System.ServiceProcess;
using System.Timers;

namespace ExcelSistemiV2
{
    public partial class Service1 : ServiceBase
    {
        private Timer timer;
        private string klasorYolu = @"C:\Users\Mac\OneDrive\ExcelYedek\StokSayim";
        private string yedekKlasoru = @"C:\Users\Mac\OneDrive\ExcelYedek\Yedekler";
        private string logDosyaYolu = @"C:\Users\Mac\OneDrive\ExcelYedek\log.txt";
        private string sonHashDosyasi = @"C:\Users\Mac\OneDrive\ExcelYedek\sonhash.txt";

        public Service1()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            try
            {
                EnsureDirectoriesExist();
                LogYaz("[SERVİS] Servis başlatıldı.");
                MailGonder("Servis Başlatıldı", "Yedekleme servisi başarıyla başlatıldı.");

                DateTime simdi = DateTime.Now;
                DateTime sonrakiSaatBasi = simdi.AddHours(1).Date.AddHours(simdi.Hour + 1);
                double ilkBeklemeSuresi = (sonrakiSaatBasi - simdi).TotalMilliseconds;

                Timer ilkTimer = new Timer(ilkBeklemeSuresi);
                ilkTimer.Elapsed += (s, e) =>
                {
                    ilkTimer.Dispose();
                    Timer_Elapsed(s, null);

                    timer = new Timer(60 * 60 * 1000);
                    timer.Elapsed += Timer_Elapsed;
                    timer.Start();
                };
                ilkTimer.Start();
            }
            catch (Exception ex)
            {
                LogYaz("[HATA - OnStart] " + ex.ToString());
                throw;
            }
        }

        private void Timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            timer?.Stop();

            try
            {
                LogYaz("[TIMER] Timer tetiklendi, yedekleme başlıyor.");

                var sayimListesiDosya = Directory.GetFiles(klasorYolu, "Sayım Listesi.xlsm", SearchOption.AllDirectories).FirstOrDefault();

                if (string.IsNullOrEmpty(sayimListesiDosya))
                {
                    LogYaz("[DOSYA YOK] Sayım Listesi.xlsm bulunamadı.");
                    timer?.Start();
                    return;
                }

                // Excel açık mı kontrol et (~$ kilit dosyası var mı?)
                string lockFilePattern = "~$" + Path.GetFileName(sayimListesiDosya);
                var kilit = Directory.GetFiles(klasorYolu, lockFilePattern, SearchOption.AllDirectories).FirstOrDefault();
                if (!string.IsNullOrEmpty(kilit))
                {
                    string mesaj = "Esenyurt’taki Excel açık olduğundan yedek alınamadı.";
                    LogYaz("[ATLANDI] " + mesaj);
                    MailGonder("Yedekleme Başarısız", mesaj);
                    timer?.Start();
                    return;
                }

                // Hash kontrol ve yedekleme
                string mevcutHash = KlasorHashOlustur(klasorYolu);
                string oncekiHash = File.Exists(sonHashDosyasi) ? File.ReadAllText(sonHashDosyasi) : "";

                if (mevcutHash == oncekiHash)
                {
                    LogYaz("[YEDEKLEME ATLANDI] Klasörde değişiklik yok.");
                }
                else
                {
                    string tarihKlasoru = Path.Combine(yedekKlasoru, DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss"));
                    Directory.CreateDirectory(tarihKlasoru);
                    YedekleTumKlasor(klasorYolu, tarihKlasoru);
                    File.WriteAllText(sonHashDosyasi, mevcutHash);
                    LogYaz("[YEDEKLEME TAMAMLANDI] Değişiklik bulundu, yedek alındı.");
                }
            }
            catch (Exception ex)
            {
                LogYaz("[HATA - Timer_Elapsed] " + ex.Message);
            }

            timer?.Start();
        }

        private string KlasorHashOlustur(string klasor)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                var dosyalar = Directory.GetFiles(klasor, "*", SearchOption.AllDirectories).OrderBy(p => p).ToList();
                foreach (var dosya in dosyalar)
                {
                    byte[] dosyaIcerigi = File.ReadAllBytes(dosya);
                    byte[] hash = sha256.ComputeHash(dosyaIcerigi);
                    sha256.TransformBlock(hash, 0, hash.Length, hash, 0);
                }
                sha256.TransformFinalBlock(new byte[0], 0, 0);
                return BitConverter.ToString(sha256.Hash).Replace("-", "").ToLower();
            }
        }

        private void YedekleTumKlasor(string kaynakKlasor, string hedefKlasor)
        {
            foreach (string kaynakDosya in Directory.GetFiles(kaynakKlasor, "*", SearchOption.AllDirectories))
            {
                string relativePath = GetRelativePath(kaynakKlasor, kaynakDosya);
                string hedefDosya = Path.Combine(hedefKlasor, relativePath);
                string hedefKlasorYolu = Path.GetDirectoryName(hedefDosya);

                if (!Directory.Exists(hedefKlasorYolu))
                    Directory.CreateDirectory(hedefKlasorYolu);

                File.Copy(kaynakDosya, hedefDosya, true);
                LogYaz("[YEDEKLENDİ] " + relativePath);
            }
        }

        private void EnsureDirectoriesExist()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(logDosyaYolu));
                Directory.CreateDirectory(yedekKlasoru);
                Directory.CreateDirectory(klasorYolu);

                if (!File.Exists(logDosyaYolu))
                    File.Create(logDosyaYolu).Close();
            }
            catch (Exception ex)
            {
                EventLog.WriteEntry("ExcelSistemiV2", "[HATA - Klasör Oluşturma] " + ex.Message, EventLogEntryType.Error);
            }
        }

        private void LogYaz(string mesaj)
        {
            try
            {
                using (StreamWriter sw = File.AppendText(logDosyaYolu))
                {
                    sw.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {mesaj}");
                }
            }
            catch
            {
                EventLog.WriteEntry("ExcelSistemiV2", "[HATA - LogYaz] " + mesaj, EventLogEntryType.Warning);
            }
        }

        private void MailGonder(string konu, string icerik)
        {
            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("gönderenmailiburayayazilir@...com");
                mail.To.Add("alicininmaili@....com");
                mail.Subject = konu;
                mail.Body = icerik;

                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new System.Net.NetworkCredential("gönderenmailiburayayazilir@...com", "buraya uygulama şifresi yazılacak");
                smtp.EnableSsl = true;
                smtp.Send(mail);
            }
            catch (Exception ex)
            {
                LogYaz("[MAIL HATA] " + ex.Message);
            }
        }

        protected override void OnStop()
        {
            timer?.Stop();
            LogYaz("[SERVİS] Servis durduruldu.");
            MailGonder("Servis Durduruldu", "Yedekleme servisi durduruldu.");
        }

        private string GetRelativePath(string basePath, string targetPath)
        {
            Uri baseUri = new Uri(AppendDirectorySeparatorChar(basePath));
            Uri targetUri = new Uri(targetPath);

            Uri relativeUri = baseUri.MakeRelativeUri(targetUri);
            return Uri.UnescapeDataString(relativeUri.ToString().Replace('/', Path.DirectorySeparatorChar));
        }

        private string AppendDirectorySeparatorChar(string path)
        {
            if (!Path.HasExtension(path) && !path.EndsWith(Path.DirectorySeparatorChar.ToString()))
            {
                return path + Path.DirectorySeparatorChar;
            }
            return path;
        }
    }
}

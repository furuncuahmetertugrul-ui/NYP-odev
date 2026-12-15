using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace AkilliEvYonetimi.Hafta3
{
    public enum CihazTuru
    {
        Lamba,
        Klima,
        GuvenlikSistemi
    }

    // ------------------------------------------------------------------
    // Arayüzler
    // ------------------------------------------------------------------
    public interface IAyarlanabilir
    {
        bool Ayarla(int deger);
    }

    public interface IBildirimServisi
    {
        void BildirimGonder(string mesaj);
    }

    // Dosya (veya başka bir ortam) kaydı için soyutlama
    public interface IKayitServisi
    {
        void Kaydet(string islem, string detay);
        List<string> GecmisiOku();
    }

    // Otomasyon senaryoları için ortak arayüz
    public interface ISenaryo
    {
        string Ad { get; }
        string Aciklama { get; }
        void Calistir(CihazYoneticisi yonetici);
    }

    // ------------------------------------------------------------------
    // Servisler
    // ------------------------------------------------------------------
    public class KonsolBildirimServisi : IBildirimServisi
    {
        public void BildirimGonder(string mesaj)
        {
            Console.WriteLine($"[Bildirim] {mesaj}");
        }
    }

    // Dosya işlemlerinden sorumlu tek sınıf. Cihaz sınıfları dosyaya dokunmaz.
    public class DosyaKayitServisi : IKayitServisi
    {
        private readonly string _dosyaYolu;

        public DosyaKayitServisi(string dosyaYolu = "islem_gecmisi.txt")
        {
            _dosyaYolu = dosyaYolu;
        }

        // Dosyanın SONUNA ekler; önceki kayıtlar silinmez.
        public void Kaydet(string islem, string detay)
        {
            string satir = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {islem} | {detay}";
            try
            {
                File.AppendAllText(_dosyaYolu, satir + Environment.NewLine, Encoding.UTF8);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                // Dosya yazılamazsa program çökmesin
                Console.WriteLine($"Uyarı: İşlem kaydı dosyaya yazılamadı ({ex.Message}).");
            }
        }

        // Dosya yoksa veya okunamazsa boş liste döner.
        public List<string> GecmisiOku()
        {
            try
            {
                if (!File.Exists(_dosyaYolu))
                {
                    return new List<string>();
                }

                return File.ReadAllLines(_dosyaYolu, Encoding.UTF8)
                           .Where(s => !string.IsNullOrWhiteSpace(s))
                           .ToList();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Console.WriteLine($"Uyarı: İşlem geçmişi okunamadı ({ex.Message}).");
                return new List<string>();
            }
        }
    }

    // ------------------------------------------------------------------
    // Cihazlar
    // ------------------------------------------------------------------
    public abstract class Cihaz
    {
        public int Kimlik { get; }
        public string Ad { get; }
        public CihazTuru Tur { get; protected set; }
        public bool AcikMi { get; private set; }

        protected Cihaz(int kimlik, string ad)
        {
            Kimlik = kimlik;
            Ad = ad;
            AcikMi = false;
        }

        public void Ac()
        {
            AcikMi = true;
        }

        public void Kapat()
        {
            AcikMi = false;
        }

        public virtual void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"[ID: {Kimlik}] Ad: {Ad} | Tür: {Tur} | Durum: {durum}");
        }
    }

    public class Lamba : Cihaz, IAyarlanabilir
    {
        private int _parlaklik;

        public int Parlaklik
        {
            get => _parlaklik;
            private set
            {
                if (value >= 1 && value <= 100)
                {
                    _parlaklik = value;
                }
            }
        }

        public Lamba(int kimlik, string ad) : base(kimlik, ad)
        {
            Tur = CihazTuru.Lamba;
            _parlaklik = 50;
        }

        public bool Ayarla(int deger)
        {
            if (deger < 1 || deger > 100)
            {
                return false;
            }

            Parlaklik = deger;
            return true;
        }

        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"[ID: {Kimlik}] Ad: {Ad} | Tür: {Tur} | Durum: {durum} | Parlaklık: %{Parlaklik}");
        }
    }

    public class Klima : Cihaz, IAyarlanabilir
    {
        private int _hedefSicaklik;

        public int HedefSicaklik
        {
            get => _hedefSicaklik;
            private set
            {
                if (value >= 16 && value <= 30)
                {
                    _hedefSicaklik = value;
                }
            }
        }

        public Klima(int kimlik, string ad) : base(kimlik, ad)
        {
            Tur = CihazTuru.Klima;
            _hedefSicaklik = 24;
        }

        public bool Ayarla(int deger)
        {
            if (deger < 16 || deger > 30)
            {
                return false;
            }

            HedefSicaklik = deger;
            return true;
        }

        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"[ID: {Kimlik}] Ad: {Ad} | Tür: {Tur} | Durum: {durum} | Hedef Sıcaklık: {HedefSicaklik} °C");
        }
    }

    public class GuvenlikSistemi : Cihaz
    {
        public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad)
        {
            Tur = CihazTuru.GuvenlikSistemi;
        }

        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"[ID: {Kimlik}] Ad: {Ad} | Tür: {Tur} | Durum: {durum}");
        }
    }

    // ------------------------------------------------------------------
    // Senaryolar
    // ------------------------------------------------------------------
    public class EvdenCikisSenaryosu : ISenaryo
    {
        public string Ad => "Evden Çıkış Senaryosu";
        public string Aciklama => "Tüm lambalar ve klimalar kapanır, güvenlik sistemi açılır.";

        public void Calistir(CihazYoneticisi yonetici)
        {
            bool guvenlikVar = false;

            foreach (Cihaz cihaz in yonetici.Cihazlar)
            {
                switch (cihaz)
                {
                    case Lamba:
                    case Klima:
                        yonetici.CihazKapat(cihaz.Kimlik);
                        break;
                    case GuvenlikSistemi:
                        yonetici.CihazAc(cihaz.Kimlik);
                        guvenlikVar = true;
                        break;
                }
            }

            if (!guvenlikVar)
            {
                Console.WriteLine("Uyarı: Sistemde güvenlik sistemi bulunmadığı için açılamadı.");
            }
        }
    }

    public class GeceSenaryosu : ISenaryo
    {
        private const int GeceParlaklik = 10;
        private const int GeceSicaklik = 26;

        public string Ad => "Gece Senaryosu";
        public string Aciklama =>
            $"Lambalar gece lambası gibi %{GeceParlaklik} parlaklıkta açık kalır, " +
            $"klima {GeceSicaklik} °C'de çalışır, güvenlik sistemi açılır.";

        public void Calistir(CihazYoneticisi yonetici)
        {
            bool guvenlikVar = false;

            foreach (Cihaz cihaz in yonetici.Cihazlar)
            {
                switch (cihaz)
                {
                    case Lamba:
                        yonetici.CihazAc(cihaz.Kimlik);
                        yonetici.CihazAyarla(cihaz.Kimlik, GeceParlaklik);
                        break;
                    case Klima:
                        yonetici.CihazAc(cihaz.Kimlik);
                        yonetici.CihazAyarla(cihaz.Kimlik, GeceSicaklik);
                        break;
                    case GuvenlikSistemi:
                        yonetici.CihazAc(cihaz.Kimlik);
                        guvenlikVar = true;
                        break;
                }
            }

            if (!guvenlikVar)
            {
                Console.WriteLine("Uyarı: Sistemde güvenlik sistemi bulunmadığı için açılamadı.");
            }
        }
    }

    // ------------------------------------------------------------------
    // Yönetici
    // ------------------------------------------------------------------
    public class CihazYoneticisi
    {
        private readonly List<Cihaz> _cihazlar;
        private readonly IBildirimServisi _bildirimServisi;
        private readonly IKayitServisi _kayitServisi;

        public IReadOnlyList<Cihaz> Cihazlar => _cihazlar.AsReadOnly();

        public CihazYoneticisi(IBildirimServisi bildirimServisi, IKayitServisi kayitServisi)
        {
            _bildirimServisi = bildirimServisi ?? throw new ArgumentNullException(nameof(bildirimServisi));
            _kayitServisi = kayitServisi ?? throw new ArgumentNullException(nameof(kayitServisi));
            _cihazlar = new List<Cihaz>();
        }

        // kayitYaz=false: program açılışındaki varsayılan cihazlar her çalıştırmada
        // dosyaya tekrar yazılmasın diye kullanılır.
        public bool CihazEkle(Cihaz yeniCihaz, bool kayitYaz = true)
        {
            if (yeniCihaz == null)
            {
                Console.WriteLine("Hata: Geçersiz cihaz nesnesi.");
                return false;
            }

            if (_cihazlar.Any(c => c.Kimlik == yeniCihaz.Kimlik))
            {
                Console.WriteLine($"Hata: {yeniCihaz.Kimlik} kimliğine sahip bir cihaz zaten mevcut.");
                return false;
            }

            _cihazlar.Add(yeniCihaz);
            _bildirimServisi.BildirimGonder($"{yeniCihaz.Ad} eklendi.");

            if (kayitYaz)
            {
                _kayitServisi.Kaydet("CİHAZ EKLEME",
                    $"{yeniCihaz.Ad} (ID: {yeniCihaz.Kimlik}, Tür: {yeniCihaz.Tur})");
            }

            return true;
        }

        public Cihaz? CihazBul(int kimlik)
        {
            return _cihazlar.FirstOrDefault(c => c.Kimlik == kimlik);
        }

        public void CihazlariListele()
        {
            if (_cihazlar.Count == 0)
            {
                Console.WriteLine("Sistemde kayıtlı cihaz bulunmamaktadır.");
                return;
            }

            foreach (var cihaz in _cihazlar)
            {
                cihaz.BilgileriGoster();
            }
        }

        public void CihazAc(int kimlik)
        {
            Cihaz? cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                Console.WriteLine($"Hata: {kimlik} kimliğine sahip bir cihaz bulunamadı.");
                return;
            }

            cihaz.Ac();
            _bildirimServisi.BildirimGonder($"{cihaz.Ad} acildi.");
            _kayitServisi.Kaydet("CİHAZ AÇMA", $"{cihaz.Ad} (ID: {cihaz.Kimlik})");
        }

        public void CihazKapat(int kimlik)
        {
            Cihaz? cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                Console.WriteLine($"Hata: {kimlik} kimliğine sahip bir cihaz bulunamadı.");
                return;
            }

            cihaz.Kapat();
            _bildirimServisi.BildirimGonder($"{cihaz.Ad} kapatildi.");
            _kayitServisi.Kaydet("CİHAZ KAPATMA", $"{cihaz.Ad} (ID: {cihaz.Kimlik})");
        }

        public void CihazAyarla(int kimlik, int deger)
        {
            Cihaz? cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                Console.WriteLine($"Hata: {kimlik} kimliğine sahip bir cihaz bulunamadı.");
                return;
            }

            if (!cihaz.AcikMi)
            {
                Console.WriteLine($"Hata: '{cihaz.Ad}' şu an kapalı. Kapalı bir cihaz ayarlanamaz.");
                return;
            }

            if (cihaz is not IAyarlanabilir ayarlanabilir)
            {
                Console.WriteLine($"Hata: '{cihaz.Ad}' ({cihaz.Tur}) ayarlanabilir bir cihaz değildir.");
                return;
            }

            bool basarili = ayarlanabilir.Ayarla(deger);
            if (!basarili)
            {
                Console.WriteLine($"Hata: '{cihaz.Ad}' için geçersiz ayar değeri ({deger}). Mevcut değer korundu.");
                return;
            }

            string detay;
            if (cihaz is Lamba lamba)
            {
                detay = $"{lamba.Ad} %{lamba.Parlaklik} parlakliga ayarlandi.";
            }
            else if (cihaz is Klima klima)
            {
                detay = $"{klima.Ad} {klima.HedefSicaklik} dereceye ayarlandi.";
            }
            else
            {
                detay = $"{cihaz.Ad} {deger} degerine ayarlandi.";
            }

            _bildirimServisi.BildirimGonder(detay);
            _kayitServisi.Kaydet("CİHAZ AYARLAMA", $"{detay} (ID: {cihaz.Kimlik})");
        }

        // Hangi senaryo olduğunu bilmez; sadece ISenaryo üzerinden çalıştırır.
        public void SenaryoCalistir(ISenaryo senaryo)
        {
            if (senaryo == null)
            {
                Console.WriteLine("Hata: Geçersiz senaryo.");
                return;
            }

            _bildirimServisi.BildirimGonder($"'{senaryo.Ad}' başlatılıyor...");
            senaryo.Calistir(this);
            _bildirimServisi.BildirimGonder($"'{senaryo.Ad}' tamamlandı.");
            _kayitServisi.Kaydet("SENARYO ÇALIŞTIRMA", senaryo.Ad);
        }

        public void IslemGecmisiniGoster()
        {
            List<string> kayitlar = _kayitServisi.GecmisiOku();

            if (kayitlar.Count == 0)
            {
                Console.WriteLine("Henüz kayıtlı bir işlem bulunmamaktadır.");
                return;
            }

            Console.WriteLine("--- İşlem Geçmişi ---");
            foreach (string satir in kayitlar)
            {
                Console.WriteLine(satir);
            }
        }
    }

    // ------------------------------------------------------------------
    // Program
    // ------------------------------------------------------------------
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
            IKayitServisi kayitServisi = new DosyaKayitServisi("islem_gecmisi.txt");
            CihazYoneticisi cihazYoneticisi = new CihazYoneticisi(bildirimServisi, kayitServisi);

            // Varsayılan cihazlar (açılış kurulumu olduğu için dosyaya yazılmaz)
            cihazYoneticisi.CihazEkle(new Lamba(1, "Salon Lambasi"), kayitYaz: false);
            cihazYoneticisi.CihazEkle(new Klima(2, "Salon Klimasi"), kayitYaz: false);
            cihazYoneticisi.CihazEkle(new GuvenlikSistemi(3, "Guvenlik Sistemi"), kayitYaz: false);

            // Program yalnızca ISenaryo'yu bilir; yeni senaryo eklemek için buraya eklemek yeterli.
            List<ISenaryo> senaryolar = new List<ISenaryo>
            {
                new EvdenCikisSenaryosu(),
                new GeceSenaryosu()
            };

            while (true)
            {
                Console.WriteLine("\n--- Akıllı Ev Cihaz Yönetim Menüsü ---");
                Console.WriteLine("1 - Cihazlari Listele");
                Console.WriteLine("2 - Cihaz Ekle");
                Console.WriteLine("3 - Cihaz Ac");
                Console.WriteLine("4 - Cihaz Kapat");
                Console.WriteLine("5 - Cihaz Ayarla");
                Console.WriteLine("6 - Senaryo Calistir");
                Console.WriteLine("7 - Islem Gecmisini Goster");
                Console.WriteLine("0 - Cikis");
                Console.Write("Seçiminiz: ");

                string? secim = Console.ReadLine();
                Console.WriteLine();

                switch (secim)
                {
                    case "1":
                        cihazYoneticisi.CihazlariListele();
                        break;
                    case "2":
                        YeniCihazEkleMenusu(cihazYoneticisi);
                        break;
                    case "3":
                        CihazKimligiAlVeIslemYap(kimlik => cihazYoneticisi.CihazAc(kimlik));
                        break;
                    case "4":
                        CihazKimligiAlVeIslemYap(kimlik => cihazYoneticisi.CihazKapat(kimlik));
                        break;
                    case "5":
                        CihazAyarlaMenusu(cihazYoneticisi);
                        break;
                    case "6":
                        SenaryoCalistirMenusu(cihazYoneticisi, senaryolar);
                        break;
                    case "7":
                        cihazYoneticisi.IslemGecmisiniGoster();
                        break;
                    case "0":
                        Console.WriteLine("Programdan çıkılıyor...");
                        return;
                    default:
                        Console.WriteLine("Geçersiz seçim! Lütfen menüdeki seçeneklerden birini girin.");
                        break;
                }
            }
        }

        static void YeniCihazEkleMenusu(CihazYoneticisi yoneticisi)
        {
            Console.Write("Cihaz Kimliği (tam sayı): ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Kimlik geçerli bir tam sayı olmalıdır.");
                return;
            }

            Console.Write("Cihaz Adı: ");
            string ad = (Console.ReadLine() ?? "").Trim();
            if (string.IsNullOrEmpty(ad))
            {
                Console.WriteLine("Hata: Cihaz adı boş olamaz.");
                return;
            }

            Console.WriteLine("Cihaz Türü Seçiniz:");
            Console.WriteLine("1 - Lamba");
            Console.WriteLine("2 - Klima");
            Console.WriteLine("3 - GuvenlikSistemi");
            Console.Write("Tür seçimi: ");

            Cihaz? yeniCihaz = Console.ReadLine() switch
            {
                "1" => new Lamba(kimlik, ad),
                "2" => new Klima(kimlik, ad),
                "3" => new GuvenlikSistemi(kimlik, ad),
                _ => null
            };

            if (yeniCihaz == null)
            {
                Console.WriteLine("Hata: Geçersiz cihaz türü seçimi.");
                return;
            }

            yoneticisi.CihazEkle(yeniCihaz);
        }

        static void CihazKimligiAlVeIslemYap(Action<int> islem)
        {
            Console.Write("Cihaz kimliğini giriniz: ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Geçerli bir kimlik giriniz.");
                return;
            }

            islem(kimlik);
        }

        static void CihazAyarlaMenusu(CihazYoneticisi yoneticisi)
        {
            Console.Write("Ayarlanacak cihazın kimliğini giriniz: ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Geçerli bir kimlik giriniz.");
                return;
            }

            Cihaz? cihaz = yoneticisi.CihazBul(kimlik);
            if (cihaz == null)
            {
                Console.WriteLine($"Hata: {kimlik} kimliğine sahip bir cihaz bulunamadı.");
                return;
            }

            if (cihaz is Lamba)
            {
                Console.Write("Yeni parlaklık değerini giriniz (1-100): ");
            }
            else if (cihaz is Klima)
            {
                Console.Write("Yeni hedef sıcaklığı giriniz (16-30 °C): ");
            }
            else
            {
                Console.Write("Ayar değerini giriniz: ");
            }

            if (!int.TryParse(Console.ReadLine(), out int deger))
            {
                Console.WriteLine("Hata: Geçerli bir sayısal değer girilmedi. Mevcut ayar korundu.");
                return;
            }

            yoneticisi.CihazAyarla(kimlik, deger);
        }

        static void SenaryoCalistirMenusu(CihazYoneticisi yoneticisi, List<ISenaryo> senaryolar)
        {
            if (senaryolar.Count == 0)
            {
                Console.WriteLine("Tanımlı senaryo bulunmamaktadır.");
                return;
            }

            Console.WriteLine("Mevcut Senaryolar:");
            for (int i = 0; i < senaryolar.Count; i++)
            {
                Console.WriteLine($"{i + 1} - {senaryolar[i].Ad}: {senaryolar[i].Aciklama}");
            }

            Console.Write("Çalıştırılacak senaryo numarası: ");
            if (!int.TryParse(Console.ReadLine(), out int secim))
            {
                Console.WriteLine("Hata: Geçerli bir sayı giriniz.");
                return;
            }

            if (secim < 1 || secim > senaryolar.Count)
            {
                Console.WriteLine("Hata: Geçersiz senaryo seçimi.");
                return;
            }

            ISenaryo secilen = senaryolar[secim - 1];
            yoneticisi.SenaryoCalistir(secilen);
        }
    }
}
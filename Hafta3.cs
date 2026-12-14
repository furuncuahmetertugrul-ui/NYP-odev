using System;
using System.Collections.Generic;
using System.Linq;

namespace AkilliEvYonetimi.Hafta3
{
    public enum CihazTuru
    {
        Lamba,
        Klima,
        GuvenlikSistemi
    }

    public interface IAyarlanabilir
    {
        bool Ayarla(int deger);
    }

    public interface IBildirimServisi
    {
        void BildirimGonder(string mesaj);
    }

    public class KonsolBildirimServisi : IBildirimServisi
    {
        public void BildirimGonder(string mesaj)
        {
            Console.WriteLine($"[Bildirim] {mesaj}");
        }
    }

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

    public class CihazYoneticisi
    {
        private readonly List<Cihaz> _cihazlar;
        private readonly IBildirimServisi _bildirimServisi;

        public CihazYoneticisi(IBildirimServisi bildirimServisi)
        {
            _bildirimServisi = bildirimServisi ?? throw new ArgumentNullException(nameof(bildirimServisi));
            _cihazlar = new List<Cihaz>();
        }

        public bool CihazEkle(Cihaz yeniCihaz)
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

            if (cihaz is Lamba lamba)
            {
                _bildirimServisi.BildirimGonder($"{lamba.Ad} %{lamba.Parlaklik} parlakliga ayarlandi.");
            }
            else if (cihaz is Klima klima)
            {
                _bildirimServisi.BildirimGonder($"{klima.Ad} {klima.HedefSicaklik} dereceye ayarlandi.");
            }
            else
            {
                _bildirimServisi.BildirimGonder($"{cihaz.Ad} {deger} degerine ayarlandi.");
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
            CihazYoneticisi cihazYoneticisi = new CihazYoneticisi(bildirimServisi);

            cihazYoneticisi.CihazEkle(new Lamba(1, "Salon Lambasi"));
            cihazYoneticisi.CihazEkle(new Klima(2, "Salon Klimasi"));
            cihazYoneticisi.CihazEkle(new GuvenlikSistemi(3, "Guvenlik Sistemi"));

            while (true)
            {
                Console.WriteLine("\n--- Akıllı Ev Cihaz Yönetim Menüsü (3. Hafta) ---");
                Console.WriteLine("1. Cihazları Listele");
                Console.WriteLine("2. Yeni Cihaz Ekle");
                Console.WriteLine("3. Cihaz Aç");
                Console.WriteLine("4. Cihaz Kapat");
                Console.WriteLine("5. Cihaz Ayarla");
                Console.WriteLine("0. Çıkış");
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
                        CihazKimligiAlVeIslemYap( kimlik => cihazYoneticisi.CihazAc(kimlik) );
                        break;
                    case "4":
                        CihazKimligiAlVeIslemYap( kimlik => cihazYoneticisi.CihazKapat(kimlik) );
                        break;
                    case "5":
                        CihazAyarlaMenusu(cihazYoneticisi);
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

            Console.Write("Ayar değerini giriniz: ");
            if (!int.TryParse(Console.ReadLine(), out int deger))
            {
                Console.WriteLine("Hata: Geçerli bir sayısal değer girilmedi. Mevcut ayar korundu.");
                return;
            }

            yoneticisi.CihazAyarla(kimlik, deger);
        }
    }
}

# Akıllı Ev Cihaz Yönetim Sistemi

## Projenin Amacı

Bu proje, C# ile yazılmış konsol tabanlı bir akıllı ev yönetim uygulamasıdır. Amacı, ev sahibinin lamba, klima ve güvenlik sistemi gibi cihazları tek tek yönetebilmesinin yanında "Evden Çıkış" veya "Gece" gibi hazır senaryoları tek seferde çalıştırabilmesini ve yapılan önemli işlemleri bir dosyadan geri okuyabilmesini sağlamaktır. Aynı zamanda nesneye yönelik programlama kavramlarını ve SOLID prensiplerini küçük bir uygulama üzerinde göstermeyi hedefler.

## Temel Özellikler

Program; cihaz listeleme, cihaz ekleme, açma, kapatma ve ayarlama (lamba parlaklığı 1-100, klima sıcaklığı 16-30 °C) işlemlerini sunar. Her işlemde ekrana bir bildirim yazılır. Menüdeki "Senaryo Çalıştır" seçeneği mevcut senaryoları listeler ve seçileni uygular: Evden Çıkış Senaryosu tüm lambaları ve klimaları kapatıp güvenlik sistemini açar, Gece Senaryosu ise lambaları %10 parlaklıkta açık bırakır, klimayı 26 °C'de açar ve güvenlik sistemini açar. Cihaz ekleme, açma, kapatma, ayarlama ve senaryo çalıştırma işlemleri islem_gecmisi.txt dosyasının sonuna tarih ve saatle eklenir, program yeniden başlatılsa bile eski kayıtlar silinmez. Menüdeki "İşlem Geçmişini Göster" seçeneği bu dosyayı okur, dosya yoksa program hata vermeden henüz kayıt bulunmadığını söyler. Olmayan kimlik, aynı kimliğin tekrar eklenmesi, geçersiz değerler, kapalı veya ayarlanamayan cihazı ayarlama, geçersiz menü veya senaryo seçimi ve sayı yerine başka değer girilmesi gibi hatalı durumlarda program mesaj verip çalışmaya devam eder.

## Kullanılan OOP Kavramları

Kapsülleme için cihaz durumları (açık/kapalı, parlaklık, sıcaklık) private set ile korunur ve yalnızca doğrulama yapan metotlarla değiştirilir. Kalıtım ile Lamba, Klima ve GuvenlikSistemi sınıfları ortak özellikleri taşıyan soyut Cihaz sınıfından türer. Çok biçimlilik, BilgileriGoster metodunun her cihazda farklı çalışmasında ve senaryoların ISenaryo arayüzü üzerinden çalıştırılmasında görülür. Soyutlama ve arayüzler (IAyarlanabilir, IBildirimServisi, IKayitServisi, ISenaryo) ortak yetenekleri tanımlar, ayrıca CihazYoneticisi servislerini constructor üzerinden alarak bileşim ve bağımlılık enjeksiyonu uygular.

## Kullanılan SOLID Prensipleri

Tek Sorumluluk prensibine göre her sınıfın tek işi vardır: cihazlar kendi durumunu tutar, dosya işlemleri yalnızca DosyaKayitServisi'nde, bildirimler KonsolBildirimServisi'nde, cihaz koleksiyonu ise CihazYoneticisi'nde yönetilir. Açık/Kapalı prensibi gereği yeni bir senaryo eklemek için ISenaryo'yu uygulayan yeni bir sınıf yazıp senaryo listesine eklemek yeterlidir, mevcut kod değişmez (yalnızca CihazAyarla içindeki bildirim mesajı cihaz türüne göre if/else ile seçildiği için bu noktada prensibe tam uyulmaz). Liskov prensibine göre Lamba, Klima ve GuvenlikSistemi, Cihaz tipinin yerine sorunsuz kullanılabilir. Arayüz Ayrımı prensibi gereği arayüzler küçüktür ve güvenlik sistemi, ayarlanamadığı için IAyarlanabilir'i uygulamaz. Bağımlılığın Tersine Çevrilmesi prensibine göre CihazYoneticisi somut sınıflara değil IBildirimServisi ve IKayitServisi soyutlamalarına bağlıdır.

## Nasıl Çalıştırılır?

.NET SDK 6.0 veya üzeri (8.0 önerilir) gereklidir. Komut satırında `dotnet new console -n AkilliEvYonetimi` ile yeni bir proje oluşturun, proje klasörüne girin, şablonla gelen Program.cs dosyasının içeriğini bu projedeki Program.cs ile değiştirin ve `dotnet run` komutunu çalıştırın. Visual Studio kullanıyorsanız Console App projesi oluşturup aynı şekilde Program.cs içeriğini değiştirin ve Ctrl + F5 ile çalıştırın. islem_gecmisi.txt dosyası programın çalıştığı klasörde oluşur ve geçmişi sıfırlamak için bu dosyayı silmeniz yeterlidir.

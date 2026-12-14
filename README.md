Cihaz Yoneticisi neden oluşturuldu? Cihaz listesini tutma, arama, açma/kapatma, ayarlama ve bildirim tetikleme sorumluluklarını Program sınıfından ayırarak yönetim mantığını tek bir yerde toplamak için oluşturuldu.

Cihaz Yoneticisi neden doğrudan KonsolBildirimServisine bağlı değildir? Bildirim yöntemini (örneğin ileride SMS veya e-posta eklendiğinde) değiştirmek istediğimizde CihazYoneticisi koduna dokunmadan farklı bir IBildirimServisi implementasyonu kullanabilmek için soyutlamaya (IBildirimServisi) bağlandı.

Bildirim servisi neden constructor üzerinden verilmektedir? Bağımlılığın dışarıdan verilmesini (Dependency Injection) sağlayarak sınıfı somut bir servise kilitlememek, farklı ortamlarda/testlerde kolayca değiştirilebilir hale getirmek için constructor üzerinden enjekte edilir.

Kullanılan SOLID prensipleri ve kullanım amaçları:
SRP (Single Responsibility Principle): Lamba/Klima/GuvenlikSistemi kendi durumunu, KonsolBildirimServisi bildirim yazmayı, CihazYoneticisi cihaz operasyonlarını, Program ise kullanıcı menüsünü üstlenir.
OCP (Open/Closed Principle): Yeni bir bildirim servisi veya cihaz türü eklendiğinde mevcut yönetici/arayüz yapısını bozmadan genişletme imkânı sunar.
LSP (Liskov Substitution Principle): Tüm türetilmiş cihaz sınıfları Cihaz yerine güvenle kullanılabilmektedir.
ISP (Interface Segregation Principle): IAyarlanabilir yalnızca ayarlanabilen cihazlara (Lamba, Klima) uygulanır; GuvenlikSistemi gereksiz bir ayar metodu taşımaya zorlanmaz.
DIP (Dependency Inversion Principle): CihazYoneticisi, somut KonsolBildirimServisi yerine IBildirimServisi arayüzüne bağımlıdır.
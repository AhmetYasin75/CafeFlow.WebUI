# CafeFlow

Design Patterns tabanlı kafe sipariş ve yönetim sistemi.
M\&Y Yazılım Eğitim Akademi — 08. Proje Case'i.

Müşteri menüyü inceler, ürünü kişiselleştirir (boyut, süt, ekstra shot, şurup), sepete ekler ve siparişini **online teslimat**, **gel-al** ya da **QR ile masadan** verir. Yönetici kategorileri düzenler, siparişleri izler ve durumlarını günceller.

## Teknolojiler

* ASP.NET Core MVC (.NET 8)
* Entity Framework Core + SQL Server (Express)
* Bootstrap 5, Bootstrap Icons, JavaScript
* Katmanlı mimari + Dependency Injection

## Mimari

Çözüm adı `CafeFlow.WebUI`, dört proje içerir. Bağımlılık yönü: **WebUI → Business → DataAccess → Entity**.

|Proje|Görev|
|-|-|
|`CafeFlow.Entity`|Tablolara karşılık gelen sınıflar (`Entities/`) ve enum'lar (`Enums/`)|
|`CafeFlow.DataAccess`|`CafeFlowContext` (Fluent API), `DbSeeder` (örnek veri), `Migrations/`|
|`CafeFlow.Business`|Servisler (`Services/`) ve tasarım desenleri (`Patterns/`), iş kuralları|
|`CafeFlow.WebUI`|Controller'lar, Admin area'sı, View'lar, ViewModel'ler|

## Kurulum

### Gereksinimler

* Visual Studio 2022 (ASP.NET workload) ve .NET 8 SDK
* SQL Server Express (`.\\\\SQLEXPRESS` örneği)

### Adımlar

1. Depoyu klonlayın ve `CafeFlow.WebUI.sln` dosyasını Visual Studio'da açın.
2. Bağlantı ayarını kontrol edin: `CafeFlow.WebUI/appsettings.json` içinde

```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=.\\\\\\\\SQLEXPRESS;Database=CafeFlowDb;Trusted\\\_Connection=True;TrustServerCertificate=True"
   }
   ```

Farklı bir SQL Server kullanıyorsanız `Server=` kısmını değiştirin.

3. Veritabanını oluşturun. **Tools → NuGet Package Manager → Package Manager Console** açın:

   * *Default project:* `CafeFlow.DataAccess`
   * *Startup project:* `CafeFlow.WebUI`

```
   Update-Database
   ```

Bu komut `Migrations/` klasöründeki migration'ı uygulayıp `CafeFlowDb` veritabanını ve tabloları oluşturur.

4. `CafeFlow.WebUI` projesini başlangıç projesi yapıp çalıştırın (F5).
Uygulama `https://localhost:7281` adresinde açılır.

### Örnek veri

Örnek veri **uygulama ilk açıldığında otomatik** eklenir (`DbSeeder`, yalnızca tablo boşsa çalışır). Elle SQL çalıştırmanız gerekmez.

* 6 kategori, 20 ürün (4'ü ana sayfada "öne çıkanlar")
* 7 özelleştirilebilir içecek, her biri için boyut / süt / ekstra shot / şurup seçenekleri
* 10 masa; QR kodları `CF-T01-ROSE` … `CF-T10-ROSE`

## Adresler

|Adres|Açıklama|
|-|-|
|`/`|Ana Sayfa|
|`/Product`|Menü (arama ve kategori filtresi)|
|`/Cart`|Sepet|
|`/qr/CF-T01-ROSE`|Masa 1'in QR bağlantısı|
|`/Admin/Category`|Kategori yönetimi|
|`/Admin/Order`|Sipariş yönetimi|

> Admin paneli için giriş (login) sistemi yoktur; case üyelik/yetkilendirme istemediği için kapsam dışı bırakılmıştır.

## Test senaryoları

1. **Gel-al siparişi:** Menüden bir içecek seçin → boyut/süt/shot/şurup belirleyin → Sepete Ekle → sepette **Gel-Al** seçin → Siparişi Tamamla → ad ve telefon girin. Sipariş numarası (`CF-XXXXXX`) görünür.
2. **Teslimat ücreti:** Sepette **Teslimat** seçince ücret ₺30 eklenir; ara toplam ₺600 ve üstüne çıkınca ücretsiz olur. Gel-al ve masa siparişinde ücret yoktur. Teslimatta adres zorunludur.
3. **QR masadan sipariş:** `/qr/CF-T01-ROSE` adresini açın. Masa doğrulanır, sipariş türü otomatik **Masada** olur. Geçersiz bir kod (`/qr/YANLIS`) reddedilir.
4. **Özelleştirmeler ayrı satır:** Aynı ürünü farklı seçeneklerle (örn. büyük + yulaf sütü, küçük + badem sütü) ekleyin; sepette ve siparişte ayrı kalemler olarak görünür.
5. **Admin durum yönetimi:** `/Admin/Order` → bir siparişin **Detay** sayfası → durum düğmeleri. İzinli geçişler: Alındı → Hazırlanıyor → Hazır → Teslim Edildi; teslim edilene kadar her aşamadan İptal. Teslim Edildi ve İptal son durumdur.
6. **Bildirimler:** Her sipariş ve durum değişikliğinden sonra `Notifications` tablosunda mutfak, kasa ve müşteri için kayıtlar oluşur.

## Simülasyonlar

Case gereği aşağıdakiler **gerçek değil, simülasyondur**:

* **Ödeme:** Gerçek ödeme altyapısı yoktur; sipariş tutarı hesaplanır ve kaydedilir, tahsilat yapılmaz.
* **Kurye:** Kurye entegrasyonu yoktur; teslimat siparişi yalnızca adres bilgisiyle kaydedilir.
* **SMS / e-posta / mutfak ve kasa bildirimleri:** Gerçek gönderim yapılmaz. Bildirimler `Notifications` tablosuna kayıt olarak yazılır.

## Uygulanan tasarım desenleri

Altı desen gerçek iş akışına bağlıdır (sınıf adı taşımakla kalmaz, çalışır). Ayrıntılar için: [docs/DESIGN\_PATTERNS.md](docs/DESIGN_PATTERNS.md)

|Desen|İş senaryosu|Klasör|
|-|-|-|
|Decorator|Ürün fiyatı = temel fiyat + boyut + süt + shot + şurup|`Business/Patterns/Decorator`|
|Strategy|Teslimat / gel-al / masa için farklı ücret kuralı|`Business/Patterns/Strategy`|
|Chain of Responsibility|Sipariş doğrulama zinciri|`Business/Patterns/ChainOfResponsibility`|
|Factory Method|Sipariş türüne göre sipariş nesnesi üretimi|`Business/Patterns/FactoryMethod`|
|Observer|Mutfak, kasa ve müşteri bildirimleri|`Business/Patterns/Observer`|
|State|Sipariş durumları arasında izinli geçişler|`Business/Patterns/State`|

## Tasarım kararları

* **Fiyat hep sunucuda hesaplanır.** Sepet oturumda (Session) yalnızca ürün ve seçenek Id'lerini tutar; fiyatı istemciden almaz.
* **QR masa kaydıyla doğrulanır:** `CafeTable.QrToken` benzersizdir; sipariş sırasında da yeniden kontrol edilir.
* **Sipariş kaydı transaction içindedir:** sipariş, müşteri, satırlar, durum günlüğü ve bildirimler birlikte kaydedilir; biri hata verirse hiçbiri kaydedilmez.
* **Sipariş satırı snapshot tutar:** ürün adı, birim fiyat ve seçenek özeti sipariş anında kopyalanır; menü sonradan değişse geçmiş sipariş bozulmaz.
* **Repository katmanı yoktur:** servisler `DbContext`'i doğrudan kullanır; case'in odağı desenlerdir.
* **İlişki bütünlüğü:** silme davranışı `Restrict`; ürünü olan kategori silinemez.

## 

\## Ekran görüntüleri



\### Müşteri arayüzü



\*\*Ana Sayfa\*\*



!\[Ana Sayfa](docs/screenshots/01-ana-sayfa.png)

!\[Ana Sayfa 2](docs/screenshots/01-ana-sayfa-2.png)

!\[Ana Sayfa 3](docs/screenshots/01-ana-sayfa-3.png)



\*\*Menü\*\*



!\[Menü](docs/screenshots/02-menu.png)

!\[Menü 2](docs/screenshots/02-menu-2.png)



\*\*Ürün Detay\*\*



!\[Ürün Detay](docs/screenshots/03-urun-detay.png)

!\[Ürün Detay 2](docs/screenshots/03-urun-detay-2.png)



\*\*Sepet\*\*



!\[Sepet](docs/screenshots/04-sepet.png)



\*\*Sipariş Formu\*\*



!\[Sipariş Formu](docs/screenshots/05-siparis-formu.png)



\*\*Sipariş Alındı\*\*



!\[Sipariş Alındı](docs/screenshots/06-siparis-alindi.png)



\### Admin paneli



\*\*Kategori Listesi\*\*



!\[Kategori Listesi](docs/screenshots/07-admin-kategori-listesi.png)



\*\*Kategori Formu\*\*



!\[Kategori Formu](docs/screenshots/08-admin-kategori-formu.png)



\*\*Sipariş Listesi\*\*



!\[Sipariş Listesi](docs/screenshots/09-admin-siparis-listesi.png)



\*\*Sipariş Detay\*\*



!\[Sipariş Detay](docs/screenshots/10-admin-siparis-detay.png)


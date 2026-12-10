# Uygulanan Tasarım Desenleri

CafeFlow'da altı tasarım deseni gerçek iş akışına bağlıdır. Her desen için amaç, kullanılan sınıflar ve hangi akışta tetiklendiği aşağıdadır. Tüm desen kodu `CafeFlow.Business/Patterns/` altındadır.

## Sipariş akışında desenlerin yeri

```
Müşteri sepeti açar (CartController.Index)
  ├─ Decorator ........ her satırın fiyatı hesaplanır
  └─ Strategy ......... sipariş türüne göre teslimat ücreti hesaplanır

Müşteri "Siparişi Onayla" der (CheckoutController → OrderService.PlaceOrderAsync)
  1. Chain of Responsibility ... sipariş doğrulanır
  2. Factory Method ............ sipariş türüne göre sipariş nesnesi üretilir
        (içinde Decorator + Strategy ile tutarlar yeniden hesaplanır)
  3. Observer .................. "yeni sipariş" olayı mutfak/kasa/müşteriye iletilir
  4. Transaction ............... sipariş + satırlar + durum günlüğü + bildirimler birlikte kaydedilir

Yönetici durum değiştirir (Admin/OrderController → OrderStatusService)
  1. State ..................... geçiş izinli mi?
  2. Observer .................. "durum değişti" olayı iletilir
  3. Transaction ............... durum + günlük + bildirimler birlikte kaydedilir
```

---

## 1. Decorator — Fiyat hesaplama

**Amaç:** Ürüne eklenen her seçeneğin (boyut, süt, ekstra shot, şurup) fiyatı temel fiyatın üstüne sarmalanarak toplanır. Yeni bir ek malzeme (örn. krema) eklemek için mevcut koda dokunmadan yeni bir sarmalayıcı sınıf yazmak yeterlidir.

**Sınıflar** (`Patterns/Decorator/`):

| Sınıf | Rol |
|---|---|
| `IPriceComponent` | Ortak sözleşme (`GetPrice`, `GetDescription`) |
| `BaseProductPrice` | Zincirin en içi: ürünün temel fiyatı |
| `PriceDecorator` | Sarmalayıcıların ortak şablonu (içtekinin fiyatına seçeneğin ek ücretini ekler) |
| `SizeDecorator`, `MilkDecorator`, `ExtraShotDecorator`, `SyrupDecorator` | Somut sarmalayıcılar |
| `ProductPriceCalculator` | Zinciri doğru sırayla kuran yardımcı |

**Tetiklendiği akış:**
- Sepet sayfası: `CartController.Index` her satırın birim fiyatını bu zincirle hesaplar.
- Sipariş doğrulama: `OrderAmountHandler` tutarı aynı zincirle yeniden hesaplar.
- Sipariş oluşturma: `OrderCreator` satır fiyatını aynı zincirle hesaplayıp `OrderDetail`'e yazar.

Fiyat ve seçenek ücretleri **her zaman sunucuda, veritabanındaki değerlerle** hesaplanır; istemciden fiyat alınmaz. (Ürün detay sayfasındaki canlı toplam yalnızca ekranda gösterim içindir.)

---

## 2. Strategy — Teslimat ücreti

**Amaç:** Her sipariş kanalının ücret kuralı ayrı bir sınıftır; hesaplayan kod hangi kuralın çalıştığını bilmez. Yeni bir kanal için yeni bir sınıf yazılır.

**Sınıflar** (`Patterns/Strategy/`):

| Sınıf | Kural |
|---|---|
| `IDeliveryFeeStrategy` | Ortak sözleşme (`CalculateFee(subtotal)`) |
| `HomeDeliveryFeeStrategy` | Online teslimat: ₺30; ara toplam ₺600 ve üstündeyse ücretsiz |
| `PickupFeeStrategy` | Gel-Al: ücretsiz |
| `DineInFeeStrategy` | QR masa: ücretsiz |
| `FeeStrategySelector` | `OrderType` değerine göre doğru kuralı seçer |

**Tetiklendiği akış:**
- Sepet sayfası: müşteri sipariş türünü seçince `CartController.Index` ücreti hesaplar.
- Sipariş oluşturma: `OrderCreator` ücreti yeniden hesaplayıp `Order.DeliveryFee`'ye yazar.

---

## 3. Chain of Responsibility — Sipariş doğrulama

**Amaç:** Doğrulama kuralları bağımsız "bekçiler" halinde zincirlenir. Her bekçi kendi kontrolünü yapar; sorun bulursa zincir orada kesilir ve müşteriye Türkçe hata gösterilir. Yeni bir kural, zincire yeni bir halka eklenerek getirilir.

**Sınıflar** (`Patterns/ChainOfResponsibility/`):

| Sınıf | Kontrol |
|---|---|
| `OrderValidationHandler` | Bekçilerin ortak şablonu (`SetNext`, `HandleAsync`) |
| `ValidationResult` | Geçti / geçmedi + hata mesajı |
| `OrderQuantityHandler` | Sepet boş değil; her satırın adedi 1–20 |
| `ProductAvailabilityHandler` | Ürün ve kategorisi aktif; seçenekler o ürüne ait, aktif ve doğru türde |
| `DeliveryAddressHandler` | Teslimatta adres dolu |
| `TableQrHandler` | Masa siparişinde QR kodu veritabanında aktif bir masayla eşleşiyor |
| `OrderAmountHandler` | Sunucuda hesaplanan tutar 0'dan büyük ve üst sınırın altında |

Zinciri `OrderValidationService` kurar. Sıra: miktar → ürün uygunluğu → adres → masa QR → tutar (önce ucuz kontroller, sonra veritabanına giden kontroller).

**Tetiklendiği akış:** `CheckoutController` (POST) → `OrderService.PlaceOrderAsync` ilk adım olarak zinciri çalıştırır. Hata varsa sipariş kaydedilmez ve mesaj formun üstünde gösterilir.

---

## 4. Factory Method — Siparişe özgü nesne oluşturma

**Amaç:** Üç kanalın ortak işleri (müşteri, satırlar, tutarlar) tek yerde, kanala özgü işler her kanalın kendi sınıfında yapılır.

**Sınıflar** (`Patterns/FactoryMethod/`):

| Sınıf | Rol |
|---|---|
| `OrderCreator` | Ortak üretim akışı + soyut `ApplyChannelRulesAsync` |
| `DeliveryOrderCreator` | Teslimat adresini müşteri kaydına yazar |
| `PickupOrderCreator` | Ek iş yok (adres ve masa tutulmaz) |
| `DineInOrderCreator` | QR koduyla masayı bulup siparişe bağlar |
| `OrderCreatorSelector` | Sipariş türüne göre doğru üreticiyi seçer |

**Tetiklendiği akış:** `OrderService.PlaceOrderAsync` doğrulamadan sonra seçiciden üreticiyi alır ve `CreateAsync` ile siparişi hazırlar. Üretici içinde Decorator (fiyat) ve Strategy (ücret) çalışır.

---

## 5. Observer — Bildirimler

**Amaç:** Sipariş verilince ya da durumu değişince ilgili bileşenler, siparişi yöneten kod onları tanımadan haberdar edilir. Yeni bir gözlemci (örn. e-posta) eklemek için servis koduna dokunulmaz; yalnızca `Program.cs`'e kayıt eklenir.

**Sınıflar** (`Patterns/Observer/`):

| Sınıf | Rol |
|---|---|
| `IOrderObserver` | Gözlemci sözleşmesi (`Update`) |
| `OrderEvent`, `OrderEventType` | Olay bilgisi (`Created`, `StatusChanged`) |
| `IOrderEventPublisher`, `OrderEventPublisher` | Yayıncı; kayıtlı bütün gözlemcilere olayı iletir (liste DI ile gelir) |
| `KitchenObserver` | Yeni sipariş ve iptali mutfağa bildirir |
| `CashierObserver` | Yeni sipariş tutarını, teslimi ve iptali kasaya bildirir |
| `CustomerNotificationObserver` | Müşteriye sipariş numarası ve durum bilgisi (simülasyon) |

Gözlemciler `Notifications` tablosuna kayıt **ekler**; kaydetmeyi (`SaveChanges`) siparişi yöneten servis yapar. Böylece bildirimler siparişle aynı transaction içinde kaydolur.

**Tetiklendiği akış:**
- Yeni sipariş: `OrderService.PlaceOrderAsync` → `Created` olayı.
- Durum değişikliği: `OrderStatusService.ChangeStatusAsync` → `StatusChanged` olayı.

---

## 6. State — Sipariş durumu geçişleri

**Amaç:** Her durumun kuralı kendi sınıfında durur: hangi durumdan hangilerine geçilebileceğini durum sınıfının kendisi söyler. İzinsiz geçiş reddedilir.

**İzinli geçişler:**

| Durum | Geçilebilecek durumlar |
|---|---|
| Alındı | Hazırlanıyor, İptal |
| Hazırlanıyor | Hazır, İptal |
| Hazır | Teslim Edildi, İptal |
| Teslim Edildi | — (son durum) |
| İptal | — (son durum) |

**Sınıflar** (`Patterns/State/`):

| Sınıf | Rol |
|---|---|
| `OrderState` | Ortak şablon (`AllowedNext`, `CanMoveTo`, `IsFinal`, `DisplayName`) |
| `ReceivedState`, `PreparingState`, `ReadyState`, `DeliveredState`, `CancelledState` | Somut durumlar |
| `OrderStateResolver` | `OrderStatus` değerinden durum sınıfını bulur |

**Tetiklendiği akış:**
- Admin sipariş detay sayfası, durum düğmelerini `AllowedNext` listesinden üretir (izinsiz geçiş düğmesi hiç çıkmaz).
- `OrderStatusService.ChangeStatusAsync` geçişi `CanMoveTo` ile yeniden kontrol eder (adres elle değiştirilse bile izinsiz geçiş reddedilir), `OrderStatusHistories` tablosuna günlük ekler ve Observer'ı tetikler.

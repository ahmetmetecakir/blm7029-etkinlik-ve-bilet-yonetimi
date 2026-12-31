# Etkinlik ve Bilet Yönetim Platformu: Tasarım Planı

BLM7029 Tasarım Şablonları, 2026-2027 Güz

## 1. Amaç, kapsam, kullanıcılar

Organizatörün etkinlik açtığı, katılımcının koltuk seçip bilet aldığı, kapı görevlisinin bileti okuttuğu bir web uygulaması.

| Kullanıcı | Yaptığı iş |
|---|---|
| Organizatör | Etkinlik açar, satış özetini görür |
| Katılımcı | Koltuk seçer, rezerve eder, öder, iptal eder |
| Kapı görevlisi | Bilet numarasıyla girişi onaylar |

**Kapsam dışı:** gerçek ödeme, gerçek e-posta/SMS gönderimi ve üyelik sistemi. Ödeme ve bildirim simüle edilir, kullanıcı rolü ekrandan seçilir. Bunlar raporun sınırlılıklar bölümüne yazılacak.

## 2. Gereksinimler

**Fonksiyonel**

- F1: Etkinlik oluşturma ve listeleme
- F2: Koltuk planından bir veya daha fazla koltuk seçip rezerve etme
- F3: Rezervasyonu ödeme; 10 dakikada ödenmezse koltuğun boşa çıkması
- F4: Bilet iptali
- F5: Girişte biletin kullanıldı olarak işaretlenmesi
- F6: Uygun olan en düşük fiyatın otomatik uygulanması
- F7: Satış ve iptal sonrası bildirim kaydı ve satış özeti

**Fonksiyonel olmayan**

- N1: Aynı koltuk iki kişiye satılamaz (veritabanında benzersizlik kısıtı ile)
- N2: Bir bildirim hatası satışı bozmaz
- N3: Tek komutla derlenip çalışır
- N4: İş kuralları arayüz ve veritabanı olmadan test edilebilir

### Değişim senaryoları: "Hangi değişiklik kolay olmalı?"

Her desen bu tablodaki bir satıra dayanır. Satırı olmayan desen projeye girmez.

| No | Beklenen değişiklik | Kolay olmasının ölçütü | Karşılığı |
|---|---|---|---|
| **D1** | Yeni fiyat kuralı eklemek (ör. son dakika indirimi) | Mevcut kurallara dokunmadan yeni sınıf | Strategy |
| **D2** | Bilet durumu veya geçiş kuralı eklemek (ör. "Devredildi") | Değişikliğin durum sınıflarında kalması | State |
| **D3** | Satış veya iptale yeni tepki eklemek (ör. SMS) | Satış kodunun hiç değişmemesi | Observer |
| **D4** | Yeni bilet türü eklemek (ör. basın bileti) | Mevcut türlere dokunmadan yeni sınıflar | Factory Method |
| **D5** | Veritabanını değiştirmek | İş kurallarının hiç değişmemesi | Katmanlı mimari + Repository |

Raporda kanıt olarak D3 gerçekten uygulanacak: SMS dinleyicisi ayrı bir commit ile eklenecek ve değişen dosyalar gösterilecek.

## 3. Mimari

**Seçim:** bağımlılıkları içe dönük katmanlı mimari. Veri erişimi Repository ile soyutlanır.

**Neden:** D5 ve N4, iş kurallarının veritabanını tanımamasını gerektiriyor.

**Neden mikroservis değil:** tek geliştirici, tek veritabanı ve küçük bir alan var. Servislere bölmek, senaryolardan hiçbirini kolaylaştırmadan ağ hatası ve dağıtık işlem yönetimi getirir.

```mermaid
flowchart TB
    subgraph Web["Web (sunum)"]
        UI["Blazor sayfaları"]
    end
    subgraph App["Application (uygulama)"]
        BS["BiletServisi"]
        FS["FiyatServisi"]
        OY["BiletOlayYayincisi"]
    end
    subgraph Dom["Domain (alan)"]
        B["Bilet, Etkinlik, Koltuk"]
        D["Durumlar, fiyat stratejileri, bilet oluşturucular"]
        R["IBiletDeposu, IEtkinlikDeposu"]
    end
    subgraph Inf["Infrastructure (altyapı)"]
        EF["EF Core depoları"]
        BL["Bildirim dinleyicileri"]
    end
    DB[("SQLite")]
    UI --> BS
    BS --> FS
    BS --> OY
    BS --> B
    BS --> R
    BS --> D
    FS --> D
    EF -.->|uygular| R
    BL -.->|dinler| OY
    EF --> DB
```

Web, Infrastructure'a yalnızca başlangıçtaki bağımlılık kayıtları için başvurur.

**Teknolojiler:** C# / .NET 10, Blazor (sunucu tarafı), EF Core + SQLite, xUnit.

## 4. Desenler

Dört GoF deseni var: bir yaratımsal, üç davranışsal. Beşinci bir desen bilerek eklenmiyor. Repository GoF deseni değildir, raporda mimari bölümünde anlatılacak.

### 4.1 Strategy (davranışsal), D1

**Problem:** Erken kayıt, öğrenci ve grup indirimleri farklı kurallarla hesaplanıyor ve kurallar sık değişiyor. Tek metotta toplanınca her yeni kural aynı `if` zincirini büyütüyor.

**Çözüm:** Her kural ayrı sınıf. `FiyatServisi` uygun kuralları dener, en düşük fiyatı seçer. İndirimler birleşmez.

**Değerlendirilen alternatifler**

- *Decorator:* indirimler üst üste binseydi uygundu. İş kuralımız tek indirim uyguladığı için gereksiz.
- *Template Method:* kuralların ortak bir algoritma iskeleti yok, kalıtım boşuna bağımlılık yaratırdı.

```mermaid
classDiagram
    class FiyatServisi {
        -IEnumerable~IFiyatStratejisi~ stratejiler
        +EnUygunFiyat(FiyatBaglami) FiyatSonucu
    }
    class IFiyatStratejisi {
        <<interface>>
        +Ad string
        +UygunMu(FiyatBaglami) bool
        +Hesapla(FiyatBaglami) decimal
    }
    FiyatServisi o--> IFiyatStratejisi
    IFiyatStratejisi <|.. NormalFiyat
    IFiyatStratejisi <|.. ErkenKayitIndirimi
    IFiyatStratejisi <|.. OgrenciIndirimi
    IFiyatStratejisi <|.. GrupIndirimi
```

| GoF katılımcısı | Projedeki sınıf |
|---|---|
| Strategy | `IFiyatStratejisi` |
| ConcreteStrategy | `NormalFiyat`, `ErkenKayitIndirimi`, `OgrenciIndirimi`, `GrupIndirimi` |
| Context | `FiyatServisi` |

**SOLID:** Açık/Kapalı (yeni kural = yeni sınıf), Tek Sorumluluk.

### 4.2 State (davranışsal), D2

**Problem:** Rezerve bilet ödenebilir ama okutulamaz, kullanılmış bilet iptal edilemez. Bu kurallar her metotta durum kontrolü olarak tekrarlanırsa yeni durum eklerken birini unutmak kolaydır.

**Çözüm:** Her durum kendi izin verdiği geçişi bilir. Geçişe **somut durum sınıfı** karar verir, `Bilet` yalnızca isteği iletir.

**Değerlendirilen alternatifler**

- *enum + switch:* az durumda daha kısa, ama her yeni durum bütün metotlardaki `switch`leri değiştirir.
- *Geçiş tablosu:* izinleri iyi gösterir, fakat geçişe özgü davranışı ayrıca bir yere yazmak gerekir.

```mermaid
stateDiagram-v2
    [*] --> Rezerve
    Rezerve --> Odendi: Ode
    Rezerve --> Iptal: IptalEt
    Rezerve --> SuresiDoldu: SureDoldur
    Odendi --> Kullanildi: Kullan
    Odendi --> Iptal: IptalEt
    Kullanildi --> [*]
    Iptal --> [*]
    SuresiDoldu --> [*]
```

```mermaid
classDiagram
    class Bilet {
        <<abstract>>
        -BiletDurumu durum
        +Ode()
        +IptalEt()
        +Kullan()
        +SureDoldur()
        ~DurumDegistir(BiletDurumu)
    }
    class BiletDurumu {
        <<abstract>>
        +Kod string
        +Ode(Bilet)
        +IptalEt(Bilet)
        +Kullan(Bilet)
        +SureDoldur(Bilet)
    }
    Bilet o--> BiletDurumu
    BiletDurumu <|-- RezerveDurumu
    BiletDurumu <|-- OdendiDurumu
    BiletDurumu <|-- KullanildiDurumu
    BiletDurumu <|-- IptalDurumu
    BiletDurumu <|-- SuresiDolduDurumu
```

| GoF katılımcısı | Projedeki sınıf |
|---|---|
| Context | `Bilet` |
| State | `BiletDurumu` |
| ConcreteState | `RezerveDurumu`, `OdendiDurumu`, `KullanildiDurumu`, `IptalDurumu`, `SuresiDolduDurumu` |

`BiletDurumu` içindeki metotlar varsayılan olarak `GecersizGecisException` fırlatır. Somut durum yalnızca izin verdiklerini geçersiz kılar.

**Veritabanı kararı:** Durum nesneleri veri taşımaz. Tabloda yalnızca `Kod` metni saklanır, EF Core dönüştürücüsü okurken kodu ilgili durum nesnesine çevirir. Kod-nesne eşlemesi tek yerdedir, iş kuralı içermez.

**SOLID:** Tek Sorumluluk, Açık/Kapalı.

### 4.3 Observer (davranışsal), D3

**Problem:** Satış ve iptal sonrasında bildirim yazılıyor, satış özeti güncelleniyor. `BiletServisi` bunları doğrudan çağırırsa her yeni tepki satış kodunu değiştirir.

**Çözüm:** Servis olayı yayınlar, kimin dinlediğini bilmez. Yayın, veritabanı kaydından sonra yapılır. Bir dinleyicinin hatası loglanır, diğerlerini durdurmaz (N2).

**Değerlendirilen alternatifler**

- *Doğrudan çağrı:* en basiti, ama servisi bütün tepkilere bağımlı kılar.
- *Mediator:* çok yönlü iletişimde anlamlı. Buradaki akış tek yönlü.
- *C# `event`:* bir abonenin hatası sonrakilerin çalışmasını engeller, N2 için yine özel kod gerekir.

```mermaid
classDiagram
    class IBiletOlayYayincisi {
        <<interface>>
        +AboneOl(IBiletOlayDinleyicisi)
        +AbonelikIptal(IBiletOlayDinleyicisi)
        +Bildir(BiletOlayi)
    }
    class IBiletOlayDinleyicisi {
        <<interface>>
        +OlayGerceklesti(BiletOlayi)
    }
    class BiletOlayYayincisi {
        -List~IBiletOlayDinleyicisi~ dinleyiciler
    }
    IBiletOlayYayincisi <|.. BiletOlayYayincisi
    BiletOlayYayincisi o--> IBiletOlayDinleyicisi
    IBiletOlayDinleyicisi <|.. EpostaBildirimDinleyicisi
    IBiletOlayDinleyicisi <|.. SatisOzetiDinleyicisi
    BiletServisi --> IBiletOlayYayincisi
```

| GoF katılımcısı | Projedeki sınıf |
|---|---|
| Subject | `IBiletOlayYayincisi` |
| ConcreteSubject | `BiletOlayYayincisi` |
| Observer | `IBiletOlayDinleyicisi` |
| ConcreteObserver | `EpostaBildirimDinleyicisi`, `SatisOzetiDinleyicisi` (kanıt adımında `SmsBildirimDinleyicisi`) |

`BiletServisi` desenin rolü değil, olayı başlatan istemcidir. Durum bilgisi `BiletOlayi` ile itilir (push modeli).

**SOLID:** Bağımlılıkların Tersine Çevrilmesi, Açık/Kapalı.

### 4.4 Factory Method (yaratımsal), D4

**Problem:** Bilet türleri farklı kurallarla oluşuyor: standart ve VIP bilet koltuk ister, VIP salon hakkı taşır, çevrim içi bilet koltuksuzdur ve erişim kodu taşır. Numara verme ve başlangıç durumu ise hepsinde aynıdır.

**Çözüm:** `BiletOlusturucu.Olustur` ortak adımları yürütür, nesneyi yaratma adımını (`BiletYarat`) alt sınıfa bırakır.

**Değerlendirilen alternatifler**

- *Simple Factory (`switch` içeren tek metot):* daha kısa, ama her yeni tür o metodu değiştirir. GoF deseni de değildir.
- *Abstract Factory:* birlikte kullanılan ürün aileleri için. Burada tek ürün var.

```mermaid
classDiagram
    class BiletOlusturucu {
        <<abstract>>
        +Tur BiletTuru
        +Olustur(BiletIstegi) Bilet
        #BiletYarat(BiletIstegi)* Bilet
    }
    class Bilet {
        <<abstract>>
        +Numara string
    }
    BiletOlusturucu <|-- StandartBiletOlusturucu
    BiletOlusturucu <|-- VipBiletOlusturucu
    BiletOlusturucu <|-- CevrimiciBiletOlusturucu
    Bilet <|-- StandartBilet
    Bilet <|-- VipBilet
    Bilet <|-- CevrimiciBilet
    StandartBiletOlusturucu ..> StandartBilet : yaratır
    VipBiletOlusturucu ..> VipBilet : yaratır
    CevrimiciBiletOlusturucu ..> CevrimiciBilet : yaratır
```

| GoF katılımcısı | Projedeki sınıf |
|---|---|
| Creator | `BiletOlusturucu` (`BiletYarat` = factory method) |
| ConcreteCreator | `StandartBiletOlusturucu`, `VipBiletOlusturucu`, `CevrimiciBiletOlusturucu` |
| Product | `Bilet` |
| ConcreteProduct | `StandartBilet`, `VipBilet`, `CevrimiciBilet` |

Doğru oluşturucu, `Tur` anahtarlı bir sözlükten bulunur; `switch` yoktur. `BiletTuru` enum olduğu için yeni türde oraya da bir değer eklenir.

**SOLID:** Açık/Kapalı, Liskov (servis bütün biletleri `Bilet` olarak kullanır).

### 4.5 Desenler birlikte: rezervasyon ve ödeme

```mermaid
sequenceDiagram
    actor K as Katılımcı
    participant S as BiletServisi
    participant F as FiyatServisi
    participant O as BiletOlusturucu
    participant B as Bilet
    participant D as BiletDurumu
    participant R as IBiletDeposu
    participant Y as BiletOlayYayincisi
    K->>S: RezerveEt(istek)
    S->>F: EnUygunFiyat(baglam)
    F-->>S: fiyat
    S->>O: Olustur(istek)
    O-->>S: bilet (Rezerve)
    S->>R: Ekle(bilet)
    S-->>K: bilet numarası
    K->>S: Ode(biletNo)
    S->>R: Getir(biletNo)
    R-->>S: bilet
    S->>B: Ode()
    B->>D: Ode(bilet)
    D->>B: DurumDegistir(Odendi)
    S->>R: Kaydet()
    S->>Y: Bildir(BiletOlayi)
    S-->>K: ödeme tamam
```

## 5. Kalite ve refactoring

**Metrikler:** Maintainability Index, cyclomatic complexity, DIT ve sınıf bağlaşımı, Microsoft'un kod metrikleri motoruyla (`Microsoft.CodeAnalysis.CodeMetrics`) alınacak. Visual Studio gerekmiyor; .NET 10 üzerinde küçük bir deneme projesinde çalıştığı doğrulandı. Raporda ölçüm yolu açıkça yazılacak.

**Refactoring örneği: fiyat hesaplama**

| Aşama | İçerik |
|---|---|
| Önce | `FiyatHesaplayici.Hesapla`: bütün indirimler tek metotta, iç içe `if` |
| Koku | Uzun metot, büyüyen koşul zinciri |
| Teknik | Extract Method, ardından Replace Conditional with Polymorphism |
| Sonra | 4.1'deki Strategy yapısı |

- Önce sürümü gerçekten yazılıp test edilecek ve commit'lenecek, metrikleri o commit'te alınacak. Aynı testler sonra da geçmeli.
- Toplam sınıf sayısı ve toplam karmaşıklık artabilir. Raporda metot başına en yüksek değer ile toplam birlikte verilecek.
- Denemede motor, `switch` *ifadesinin* kollarını karmaşıklığa saymadı. Önce/sonra karşılaştırması bu yüzden `if` ile yazılmış kod üzerinden yapılacak.

**Testler:** fiyat kuralları ve sınır değerleri, izinli ve yasak bütün durum geçişleri, hatalı dinleyicinin satışı bozmaması, bilet türleri, aynı koltuğun iki kez satılamaması.

## 6. Yapım sırası

| # | Adım |
|---|---|
| 1 | Depo, çözüm iskeleti, README, `.gitignore` |
| 2 | Etkinlik, koltuk ve veritabanı |
| 3 | Fiyat hesaplamanın desensiz sürümü, testleri ve "önce" metrikleri |
| 4 | Strategy'ye refactoring ve "sonra" metrikleri |
| 5 | Factory Method ile bilet türleri |
| 6 | State ile bilet yaşam döngüsü |
| 7 | Observer ile bildirim ve satış özeti |
| 8 | Web ekranları: etkinlik listesi, koltuk planı, biletlerim, giriş kontrolü, satış özeti |
| 9 | D3 kanıtı: SMS dinleyicisini ekleme |
| 10 | Son metrikler, rapor, sunum, demo videosu |

**Zaman kalırsa:** iptalde bekleme listesine haber veren dinleyici, QR kodlu bilet, yapay zekâ ile etkinlik açıklaması üretme.

```
src/BiletPlatformu.Domain
src/BiletPlatformu.Application
src/BiletPlatformu.Infrastructure
src/BiletPlatformu.Web
tests/BiletPlatformu.Tests
tools/MetrikOlcer
docs/
```

Çalıştırma: `dotnet run --project src/BiletPlatformu.Web` (veritabanı ve örnek veriler ilk açılışta oluşur).

## 7. Teslim listesi

- [ ] 12-20 sayfa PDF rapor (kapakta depo bağlantısı, 150-250 kelime özet)
- [ ] Bileşen, sınıf ve sekans diyagramları
- [ ] Her desen için rol tablosu, alternatif ve kod kesiti
- [ ] Metrik tablosu ve refactoring önce/sonra
- [ ] Test sayısı ve kapsam oranı
- [ ] "Bir desen gereksiz karmaşıklık getirdi mi?" tartışması
- [ ] Tek stilde kaynakça (IEEE)
- [ ] Ekran görüntüleri, kurulum adımları, yapay zekâ kullanım beyanı
- [ ] README ve düzenli commit geçmişi olan GitHub deposu
- [ ] 3-5 dakikalık demo videosu
- [ ] Sunum

# Etkinlik ve Bilet Yönetim Platformu: Tasarım Kararları

BLM7029 Tasarım Şablonları, 2026-2027 Güz

Bu belge neyin neden kullanıldığını ve neyin neden kullanılmadığını anlatır. Sıra bilinçli: önce problem, sonra beklenen değişiklikler, en son desen.

## 1. Amaç, kapsam, kullanıcılar

Koltuklu etkinliklerin açıldığı, biletlerinin satıldığı ve girişte kontrol edildiği bir web uygulaması.

| Rol | Yaptığı iş |
|---|---|
| Organizatör | Etkinlik açar, satışları görür, gerekirse bilet iptal eder |
| Katılımcı | Koltuk seçer, rezerve eder, öder, kendi biletini iptal eder |
| Görevli | Girişte bileti veya erişim kodunu onaylar |

**Kapsam dışı:** gerçek ödeme, gerçek e-posta/SMS gönderimi, şifreli üyelik. Ödeme ve gönderim simüle edilir, kullanıcı hazır listeden seçilir.

## 2. Gereksinimler ve iş kuralları

**Fonksiyonel**

- F1: Etkinlik açma ve listeleme
- F2: Koltuk planından bir veya daha fazla koltuk rezerve etme
- F3: Rezervasyonu ödeme; 10 dakikada ödenmezse koltuğun boşa çıkması
- F4: Bilet iptali ve iade tutarının hesaplanması
- F5: Girişte biletin kullanılmış olarak işaretlenmesi
- F6: Hak edilen indirimlerden en avantajlısının uygulanması
- F7: Satış ve iptalde bildirim oluşması, açık koltuk planlarının anında güncellenmesi
- F8: Her rolün yalnızca kendi işlemini yapabilmesi

**Fonksiyonel olmayan**

- N1: Aynı koltuk iki kişiye satılamaz
- N2: Bir bildirimin hata vermesi satışı bozmaz
- N3: Tek komutla derlenip çalışır
- N4: İş kuralları arayüz ve veritabanı olmadan test edilebilir

**İş kuralları**

| Konu | Kural |
|---|---|
| İndirim | Erken kayıt (30 gün ve öncesi) %20, öğrenci %25, grup (5 ve üzeri bilet) %15. İndirimler birleşmez, en düşük fiyat uygulanır. |
| Bilet türü | Standart: ilk iki sıra dışı. VIP: yalnızca ilk iki sıra, taban fiyat 1,5 kat. Çevrim içi: koltuk yok, erişim kodu var, taban fiyat yarısı. |
| İptal | Ödenmemiş bilette iade yoktur. Ödenmiş bilette etkinliğe 24 saat veya daha fazla varsa tam iade, daha azsa iade yok. |
| Kapanan bilet | Kullanılmış, iptal edilmiş veya süresi dolmuş bilet bir daha değişmez. |

### Değişim senaryoları: "Hangi değişiklik kolay olmalı?"

Tasarımın temeli bu tablodur. Buradaki bir satıra bağlanamayan desen projeye girmez.

| No | Beklenen değişiklik | Neden bekliyoruz? | Kolay sayılmasının ölçütü | Çözüm |
|---|---|---|---|---|
| **D1** | Yeni indirim kuralı | Kampanyalar her sezon değişir | Mevcut kurallar değişmez | Strategy |
| **D2** | Yeni bilet durumu veya durum davranışı | İade ve devir politikaları değişir | Değişiklik durum sınıflarında kalır | State |
| **D3** | Satışa yeni tepki (ör. SMS) | Bildirim kanalları zamanla artar | Satış kodu değişmez | Observer |
| **D4** | Yeni bilet türü (ör. davetiye) | Her etkinlik farklı bilet satmak ister | Mevcut türler ve satış kodu değişmez | Factory Method |
| **D5** | Veri saklama yöntemi | SQLite büyümede yetmeyebilir | İş kuralları değişmez | Clean Architecture + Repository |
| **D6** | Kimin neyi yapabileceği | Yeni rol gelebilir, yetki daralabilir | Satış kodu değişmez | Proxy |

## 3. Kararlar nasıl verildi?

Her desen adayına aynı üç soru soruldu:

1. **Gerçek bir değişim senaryosu var mı?** Yoksa desen kullanılmaz (YAGNI).
2. **Daha basit bir çözüm yeter mi?** Yetiyorsa basit olan seçilir (KISS).
3. **Getirdiği karmaşıklık kazancına değer mi?** Her desenin bedeli açıkça yazılır.

23 GoF deseninin 5'i kullanıldı, 18'i kullanılmadı. Kullanılmayanların gerekçesi 6. bölümde.

## 4. Mimari

### 4.1 Seçim: Clean Architecture

Bağımlılıklar hep içe, iş kurallarına doğru bakar. `Domain` kimseyi tanımaz.

```mermaid
flowchart TB
    subgraph Web["Web (sunum)"]
        UI["Blazor ekranları"]
        KP["KoltukPlani"]
    end
    subgraph Inf["Infrastructure (altyapı)"]
        EF["EF Core depoları"]
        EB["EpostaBildirimDinleyicisi"]
    end
    subgraph App["Application (kullanım senaryoları)"]
        PX["YetkiKontrolluBiletServisi"]
        BS["BiletServisi"]
        OY["BiletOlayYayincisi"]
    end
    subgraph Dom["Domain (iş kuralları)"]
        B["Etkinlik, Koltuk, Bilet"]
        K["Fiyat stratejileri, bilet durumları, bilet oluşturucular"]
        R["IEtkinlikDeposu, IBiletDeposu"]
    end
    DB[("SQLite")]
    UI --> PX
    PX --> BS
    BS --> B
    BS --> K
    BS --> R
    BS --> OY
    KP -.->|dinler| OY
    EB -.->|dinler| OY
    EF -.->|uygular| R
    EF --> DB
```

**Neden?** D5 ve N4, iş kurallarının veritabanını tanımamasını istiyor. Klasik katmanlı mimaride iş katmanı veri katmanına bağımlıdır. Clean Architecture'da ise depo arayüzü `Domain` içindedir, veri katmanı ona uyar. Bu, SOLID'deki Bağımlılıkların Tersine Çevrilmesi ilkesinin mimari ölçekteki halidir.

**Bedeli:** Daha fazla proje ve arayüz. Çok küçük bir uygulamada gereksiz olurdu.

**Kanıtı:** `KatmanBagimlilikTestleri`, `Domain` başka bir katmana veya kütüphaneye bağlanırsa testi düşürür.

**Repository:** GoF deseni değildir, veri erişimini koleksiyon gibi gösteren mimari bir desendir. EF Core'un `DbContext`'i de benzer iş görür. Yine de kullanıyoruz, çünkü `DbContext`'i doğrudan kullanmak `Domain` ve `Application`'ı EF Core'a bağlardı.

### 4.2 Elenen mimariler

| Mimari | Neden seçilmedi? | Ne zaman seçilirdi? |
|---|---|---|
| Klasik katmanlı | İş kuralları veri katmanına bağlanır, D5 ve N4 zorlaşır | Kuralı az, veri girişi ağırlıklı uygulamada |
| MVC | Yalnızca sunumu düzenler, iş kurallarının yerini söylemez. Clean ile birlikte kullanılabilirdi; ancak canlı koltuk planı için ek JavaScript ve SignalR kodu gerekirdi | Sayfa sayfa çalışan, anlık güncelleme istemeyen sitede |
| MVVM | Masaüstü ve mobil bağlama modeline yöneliktir. Blazor bileşeni bağlamayı zaten yapar | WPF veya MAUI uygulamasında |
| Mikroservis | Tek geliştirici, tek veritabanı, küçük alan. Ağ hatası, dağıtık işlem ve ayrı dağıtım yükü getirir, hiçbir senaryoyu kolaylaştırmaz | Ayrı ekipler ve ayrı ölçeklenen parçalar olsaydı |
| Saga, Circuit Breaker, API Gateway | Dağıtık sistem sorunlarını çözer. Bizde tek süreç ve tek veritabanı işlemi var | Mikroservise geçilseydi |
| CQRS | Okuma ve yazma aynı modeli rahatça kullanıyor | Okuma yükü ve modeli yazmadan çok farklılaşsaydı |
| Event-Driven (mesaj kuyruğu ile) | Olay fikrini süreç içinde Observer ile kullanıyoruz. Kuyruk ayrı kurulum ister, N3'ü bozar | Olayları başka uygulamalar da dinleseydi |
| DDD | Kısmen: iş kuralı taşıyan varlıklar, depo arayüzü, alan diliyle adlandırma. Sınırlı bağlamlar gibi stratejik kısmı yok | Birden çok alt alan ve ekip olsaydı |

### 4.3 Teknoloji

| Seçim | Neden? | Elenen |
|---|---|---|
| C# / .NET 10 | Uzun destekli sürüm, istenen kod metrikleri bu platforma ait | .NET 11: kısa destekli. Java: metrik aracı farklı |
| Blazor (sunucu tarafı) | Sunucudaki olay açık ekrana doğrudan yansır, ayrı API gerekmez | React + API: ikinci dil ve proje. MVC: 4.2'de |
| SQLite | Kurulum istemez, N3'ü sağlar | SQL Server, PostgreSQL: sunucu kurulumu ister |
| EF Core | Nesne-tablo eşlemesi, durum nesnesini metne çevirme desteği | Dapper: SQL ve eşleme elle yazılır |
| xUnit | .NET'te yaygın, sade | NUnit, MSTest: belirgin bir üstünlük yok |

**Blazor'un bedeli:** Sunucu her açık ekran için bağlantı ve bellek tutar. Çok büyük kullanıcı sayısında başka bir seçim gerekir.

## 5. Kullanılan desenler

| Desen | Aile | Senaryo | Bir cümleyle |
|---|---|---|---|
| Strategy | Davranışsal | D1 | Fiyat kuralları değiştirilebilir parçalar |
| State | Davranışsal | D2 | Biletin davranışı durumuna göre değişir |
| Observer | Davranışsal | D3 | Satış olur, ilgilenenler haberdar edilir |
| Factory Method | Yaratıcı | D4 | Hangi biletin yaratılacağına alt sınıf karar verir |
| Proxy | Yapısal | D6 | Servisin önünde yetki kontrolü yapan vekil |

### 5.1 Strategy: fiyat kuralları (D1)

**Problem.** Desensiz hali tek metotta büyüyen bir koşul zinciridir:

```csharp
if (gunKaldi >= 30) enDusuk = Math.Min(enDusuk, taban * 0.80m);
if (ogrenciMi)      enDusuk = Math.Min(enDusuk, taban * 0.75m);
if (adet >= 5)      enDusuk = Math.Min(enDusuk, taban * 0.85m);
// her kampanyada bu metot yeniden açılır
```

**Çözüm.** Her kural ayrı sınıf. `FiyatServisi` uygun kuralları çalıştırır, en düşük sonucu seçer.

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

| GoF rolü | Projedeki sınıf |
|---|---|
| Strategy | `IFiyatStratejisi` |
| ConcreteStrategy | `NormalFiyat`, `ErkenKayitIndirimi`, `OgrenciIndirimi`, `GrupIndirimi` |
| Context | `FiyatServisi` |

**Klasik halinden farkı.** GoF örneklerinde Context genellikle tek strateji tutar. Bizde listesini tutar, çünkü "en avantajlısını uygula" kuralı hepsinin denenmesini gerektirir. Algoritmaların ortak arayüzle değiştirilebilir olması aynıdır.

**Neden alternatifler değil?**

- *Decorator:* indirimleri üst üste bindirir. Bizim kuralımız birleşmeye izin vermiyor.
- *Chain of Responsibility:* ilk uygun kural işi üstlenir ve zincir durur. Biz hepsini karşılaştırıyoruz.
- *Template Method:* kuralların ortak bir algoritma iskeleti yok.
- *`if` zinciri:* üç kural için kısa ve yeterli olabilir. D1 kuralların sürekli değişeceğini söylediği için seçilmedi.

**Bedeli.** Bir metot yerine altı tür. Fiyatın nasıl çıktığını görmek için birkaç dosyaya bakmak gerekir.

### 5.2 State: bilet yaşam döngüsü (D2)

**Problem.** Aynı işlem duruma göre farklı sonuç verir. Desensiz halinde her metot durumu yeniden sorgular:

```csharp
public decimal IptalEt(DateTime simdi)
{
    if (Durum == "Rezerve") { Durum = "Iptal"; return 0; }
    if (Durum == "Odendi")  { Durum = "Iptal"; return IadeHesapla(simdi); }
    throw new GecersizGecisException();
}
// Ode, Kullan ve SureDoldur da aynı kontrolleri tekrarlar
```

5 durum ve 4 işlem, 20 birleşim eder. Bunların yalnızca 5'i geçerlidir.

```mermaid
stateDiagram-v2
    [*] --> Rezerve
    Rezerve --> Odendi: Ode
    Rezerve --> Iptal: IptalEt (iade yok)
    Rezerve --> SuresiDoldu: SureDoldur
    Odendi --> Kullanildi: Kullan
    Odendi --> Iptal: IptalEt (iade hesaplanır)
    Kullanildi --> [*]
    Iptal --> [*]
    SuresiDoldu --> [*]
```

**Çözüm.** Her durum bir sınıf. `Bilet` isteği o anki durumuna iletir, sonraki duruma somut durum karar verir.

```mermaid
classDiagram
    class Bilet {
        <<abstract>>
        -BiletDurumu durum
        +Ode()
        +IptalEt(DateTime) decimal
        +Kullan()
        +SureDoldur()
        ~DurumDegistir(BiletDurumu)
    }
    class BiletDurumu {
        <<abstract>>
        +Kod string
        +Ode(Bilet)
        +IptalEt(Bilet, DateTime) decimal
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

| GoF rolü | Projedeki sınıf |
|---|---|
| Context | `Bilet` |
| State | `BiletDurumu` |
| ConcreteState | `RezerveDurumu`, `OdendiDurumu`, `KullanildiDurumu`, `IptalDurumu`, `SuresiDolduDurumu` |

`BiletDurumu` metotları varsayılan olarak `GecersizGecisException` fırlatır. Somut durum yalnızca izin verdiği işlemi geçersiz kılar. Böylece unutulan bir kural "izin var" değil "izin yok" sonucunu verir.

**Veritabanı.** Durum nesneleri veri taşımaz, tabloda yalnızca `Kod` saklanır. EF Core okurken kodu durum nesnesine çevirir.

**Neden alternatifler değil?**

- *enum + `switch`:* yeni durum, bütün metotlardaki `switch`leri değiştirir. Birini unutmak kolaydır.
- *Geçiş tablosu:* yalnızca izin sorusu olsaydı en iyi seçenekti. Bizde iptal davranışı da duruma göre değişiyor.
- *Strategy:* yapısı benzer, amacı farklı. Stratejiler birbirini tanımaz, seçimi dışarısı yapar. Durumlar ise birbirine geçer.

**Bedeli.** Beş küçük sınıf. Yeni *durum* eklemek kolaydır, yeni *işlem* eklemek ise ortak sınıfı ve ilgili durumları değiştirir. Bütün akışı tek dosyada görmek zorlaşır, bu yüzden durum diyagramı belgede tutulur.

### 5.3 Observer: satışa tepkiler (D3)

**Problem.** Bilet satılınca e-posta oluşmalı ve o etkinliğe bakan herkesin ekranında koltuk dolu görünmeli. Doğrudan çağrıda satış kodu hepsini tanımak zorunda kalır:

```csharp
eposta.Gonder(bilet);
ekran1.Yenile(bilet);   // hangi ekranlar açık? servis bunu bilemez
sms.Gonder(bilet);      // her yeni tepkide satış kodu değişir
```

**Çözüm.** Servis olayı yayınlar, kimin dinlediğini bilmez.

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
    IBiletOlayDinleyicisi <|.. KoltukPlani
    BiletServisi --> IBiletOlayYayincisi
```

| GoF rolü | Projedeki sınıf |
|---|---|
| Subject | `IBiletOlayYayincisi` |
| ConcreteSubject | `BiletOlayYayincisi` |
| Observer | `IBiletOlayDinleyicisi` |
| ConcreteObserver | `EpostaBildirimDinleyicisi`, `KoltukPlani` (ekran bileşeni); değişim deneyinde `SmsBildirimDinleyicisi` |

- **Çalışırken abonelik:** Koltuk planı ekranı açılınca abone olur, kapanınca ayrılır. Dinleyiciler derleme anında bilinemez, Observer'ı gerçekten gerekli kılan budur.
- **Push modeli:** Gereken bilgi `BiletOlayi` içinde gönderilir, dinleyici geri dönüp sormaz.
- **Zamanlama:** Olay, veritabanı kaydından sonra yayınlanır. Bir dinleyicinin hatası loglanır, diğerlerini ve satışı durdurmaz (N2).
- **Roller:** `BiletServisi` desenin parçası değil, olayı başlatan istemcidir.

**Neden alternatifler değil?**

- *Doğrudan çağrı:* açık ekranların listesi önceden bilinemez.
- *Mediator:* nesnelerin karşılıklı konuştuğu durumlar içindir. Bizde akış tek yönlü.
- *C# `event`:* Observer'ın dile gömülü halidir. Bir abonenin hatası sonrakileri engeller, N2 için yine özel kod gerekir. Açık arayüz rolleri de görünür kılar.
- *Mesaj kuyruğu:* 4.2'de açıklandı.

**Kapsamda sadeleştirme:** Satış özeti Observer ile tutulmaz, veritabanından sorgulanır. Ayrı bir sayaç tutmak aynı bilgiyi iki yerde saklamak olurdu (DRY).

**Bedeli.** Akış koddan doğrudan okunmaz, "satınca ne oluyor?" sorusu için dinleyicilere bakmak gerekir. Ayrılmayan ekran bellekte kalır, bu yüzden ekran kapanırken abonelik mutlaka iptal edilir.

### 5.4 Factory Method: bilet türleri (D4)

**Problem.** Bilet türleri yalnızca fiyatla değil, oluşma kuralıyla da ayrılır: VIP belirli sıraları ister, çevrim içi bilet koltuk istemez ama erişim kodu üretir. Desensiz halinde satış kodunda türlere göre dallanma olur:

```csharp
if (tur == "VIP") { /* sıra kontrolü */ bilet = new VipBilet(...); }
else if (tur == "Cevrimici") { /* kod üret */ bilet = new CevrimiciBilet(...); }
else bilet = new StandartBilet(...);
```

**Çözüm.** `Olustur` ortak adımları yürütür: koşulları doğrula, bileti yarat, numara ver. Yaratma adımı alt sınıfındır.

```mermaid
classDiagram
    class BiletOlusturucu {
        <<abstract>>
        +Kod string
        +TabanFiyat(Etkinlik) decimal
        +Olustur(BiletIstegi) Bilet
        #KosullariDogrula(BiletIstegi)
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

| GoF rolü | Projedeki sınıf |
|---|---|
| Creator | `BiletOlusturucu` (`BiletYarat` factory method'dur) |
| ConcreteCreator | `StandartBiletOlusturucu`, `VipBiletOlusturucu`, `CevrimiciBiletOlusturucu` |
| Product | `Bilet` |
| ConcreteProduct | `StandartBilet`, `VipBilet`, `CevrimiciBilet` |

- **Seçim:** Doğru oluşturucu, `Kod` değerine göre kayıtlı oluşturucular arasından bulunur. Tür listesi ekrana da buradan gelir, `enum` ve `switch` yoktur.
- **Yeni türün gerçek maliyeti:** iki yeni sınıf, bir bağımlılık kaydı, bir veritabanı eşlemesi. Satış kodu değişmez.
- **Template Method ilişkisi:** `Olustur` sabit adımlı bir iskelettir, yani Template Method'dur. İki desen sık sık birlikte görülür. Ayrı bir desen olarak saymıyoruz.

**Neden alternatifler değil?**

- *Simple Factory (tek metotta `switch`):* her yeni tür aynı metodu değiştirir. GoF deseni de değildir.
- *Abstract Factory:* birlikte kullanılması gereken ürün aileleri içindir. Bizde tek ürün var.
- *Builder:* çok adımlı ve isteğe bağlı parçalı kurulum içindir. Biletin parçaları sabit.
- *Tek `Bilet` sınıfı + tür alanı:* türler yalnızca veriyle ayrılsaydı doğru seçim buydu. Koşul ve içerik farkı olduğu için seçilmedi.

**Bedeli.** İki paralel sınıf hiyerarşisi. Beş desen içinde gerekçesi en çok tartışılabilecek olan budur, raporun 7. bölümünde metriklerle değerlendirilecek.

### 5.5 Proxy: yetki kontrolü (D6)

**Problem.** Kontrol `BiletServisi` içinde olursa her metot yetkiyle başlar ve satış ile yetki aynı sınıfta karışır:

```csharp
public void Kullan(string biletNo)
{
    if (kullanici.Rol != Rol.Gorevli) throw new YetkisizIslemException();
    // asıl iş ancak burada başlıyor
}
```

**Çözüm.** Koruma vekili (protection proxy). Vekil, servisle aynı arayüzü uygular, yetkiyi denetler ve izin varsa isteği iletir. Ekranlar farkı bilmez.

```mermaid
classDiagram
    class IBiletServisi {
        <<interface>>
        +RezerveEt(RezervasyonIstegi)
        +Ode(string biletNo)
        +IptalEt(string biletNo) decimal
        +Kullan(string biletNo)
    }
    class YetkiKontrolluBiletServisi {
        -IBiletServisi asil
        -IAktifKullanici kullanici
    }
    IBiletServisi <|.. BiletServisi
    IBiletServisi <|.. YetkiKontrolluBiletServisi
    YetkiKontrolluBiletServisi --> IBiletServisi : iletir
    YetkiKontrolluBiletServisi --> IAktifKullanici
    BiletEkranlari --> IBiletServisi
```

| GoF rolü | Projedeki sınıf |
|---|---|
| Subject | `IBiletServisi` |
| RealSubject | `BiletServisi` |
| Proxy | `YetkiKontrolluBiletServisi` |
| Client | Blazor ekranları |

| İşlem | İzin verilen |
|---|---|
| Rezerve etme | Katılımcı |
| Ödeme | Biletin sahibi |
| İptal | Biletin sahibi veya organizatör |
| Kullanma | Görevli |

Etkinlik açma yetkisi de aynı yolla, `YetkiKontrolluEtkinlikServisi` ile denetlenir.

**Neden alternatifler değil?**

- *Decorator:* yapısı neredeyse aynıdır, amacı farklıdır. Decorator işe yeni davranış ekler, Proxy işe erişimi denetler. Vekilimiz isteği hiç iletmeyebilir.
- *ASP.NET Core yetkilendirmesi:* gerçek üyelikte kimlik için mutlaka kullanılırdı. Bizde giriş sistemi yok. Ayrıca yalnızca sayfayı korumak, işlemi başka bir yerden çağıranı durdurmaz.
- *Düğmeyi gizlemek:* kullanım kolaylığıdır, güvenlik değildir. Kontrol yine serviste yapılmalı.
- *Facade:* karmaşık bir alt sistemi sadeleştirir, arayüzü farklıdır. Proxy'nin arayüzü asıl nesneyle aynıdır.

**Bedeli.** Arayüze eklenen her metot vekile de eklenir. Sahiplik kontrolü bileti bir kez fazladan okutur.

### 5.6 Desenler birlikte: rezervasyon ve ödeme

```mermaid
sequenceDiagram
    actor K as Katılımcı
    participant P as YetkiKontrolluBiletServisi
    participant S as BiletServisi
    participant O as BiletOlusturucu
    participant F as FiyatServisi
    participant B as Bilet
    participant D as RezerveDurumu
    participant R as IBiletDeposu
    participant Y as BiletOlayYayincisi
    K->>P: RezerveEt(istek)
    P->>P: rol uygun mu?
    P->>S: RezerveEt(istek)
    S->>O: TabanFiyat(etkinlik)
    O-->>S: taban
    S->>F: EnUygunFiyat(baglam)
    F-->>S: fiyat
    S->>O: Olustur(istek)
    O-->>S: bilet (Rezerve)
    S->>R: Ekle(bilet)
    S->>Y: Bildir(rezerve edildi)
    Y-->>K: açık koltuk planları güncellenir
    K->>P: Ode(biletNo)
    P->>P: biletin sahibi mi?
    P->>S: Ode(biletNo)
    S->>R: Getir(biletNo)
    R-->>S: bilet
    S->>B: Ode()
    B->>D: Ode(bilet)
    D->>B: DurumDegistir(Odendi)
    S->>R: Kaydet()
    S->>Y: Bildir(ödendi)
```

## 6. Kullanılmayan GoF desenleri

| Desen | Ne işe yarar? | Neden kullanılmadı? |
|---|---|---|
| **Yaratıcı** | | |
| Abstract Factory | Uyumlu ürün aileleri yaratır | Ürün ailesi yok, tek ürün var |
| Builder | Karmaşık nesneyi adım adım kurar | Nesneler tek adımda ve zorunlu bilgilerle kuruluyor |
| Prototype | Nesneyi kopyalayarak çoğaltır | Etkinlik kopyalama gereksinimi yok |
| Singleton | Tek örnek ve genel erişim | Tek örnek gerektiğinde bağımlılık kapsayıcısı sağlıyor. Genel erişim noktası gizli bağımlılık yaratır ve testi zorlaştırır |
| **Yapısal** | | |
| Adapter | Uyumsuz arayüzü çevirir | Bağlanılan dış servis yok. Gerçek ödeme sağlayıcısı gelseydi ilk eklenecek desen olurdu |
| Bridge | İki boyutu bağımsız geliştirir | Bildirimde tek boyut değişiyor: kanal |
| Composite | Parça-bütün ağacını tek tip yönetir | Koltuk planı düz: sıra ve numara. Salon, blok, balkon iç içe olsaydı uygundu |
| Decorator | Davranışı üst üste ekler | İndirimler birleşmiyor |
| Facade | Alt sisteme sade giriş sunar | `BiletServisi` benzer kolaylık sağlar ama hazır bir alt sistemi sarmalamaz, kullanım senaryosunu yürütür |
| Flyweight | Çok sayıda nesnede ortak veriyi paylaşır | Bir etkinlikte en fazla 780 koltuk var, bellek sorunu yok. Durum nesneleri paylaşılır ama amaç bellek değil |
| **Davranışsal** | | |
| Chain of Responsibility | İsteği uygun olana dek iletir | Fiyatta hepsi karşılaştırılır, ilk uygun olan seçilmez |
| Command | İşlemi nesneye çevirir | Geri alma, kuyruk veya makro gereksinimi yok |
| Interpreter | Küçük bir dili yorumlar | Yorumlanacak dil yok |
| Iterator | Koleksiyonu gezer | C# `foreach` ile hazır geliyor |
| Mediator | Çok yönlü iletişimi toplar | İletişim tek yönlü |
| Memento | Eski durumu saklar ve geri yükler | Bilet eski durumuna dönmez, iptal yeni bir durumdur |
| Template Method | İskeleti sabitler, adımı alt sınıfa bırakır | Ayrı bir çözüm olarak seçilmedi, Factory Method'un içinde doğal olarak var |
| Visitor | Sabit hiyerarşiye yeni işlemler ekler | Yeni işlem değil yeni tür bekliyoruz (D4), Visitor bunu zorlaştırırdı |

**Desenle çözülmeyenler:** Aynı koltuğun iki kez satılması veritabanındaki benzersizlik kısıtıyla önlenir (N1). Süresi dolan rezervasyonları arka plan görevi kapatır. İade kuralı tek olduğu için ayrı bir Strategy değildir.

## 7. Tasarım ilkeleri

| İlke | Projede nerede? | İhlal edilseydi |
|---|---|---|
| **S** Tek Sorumluluk | Satış `BiletServisi`, yetki Proxy, fiyat stratejiler | Yetki değişince satış kodu bozulabilirdi |
| **O** Açık/Kapalı | Yeni indirim, tür veya dinleyici yeni sınıfla gelir | Her kampanyada çalışan kod yeniden açılırdı |
| **L** Yerine Geçme | Her bilet türü aynı yaşam döngüsüne uyar | Çevrim içi bilet `Kullan` çağrısında hata verseydi giriş ekranı türü sormak zorunda kalırdı |
| **I** Arayüz Ayrımı | Etkinlik ve bilet depoları ayrı; süre doldurma ekranların kullandığı `IBiletServisi`'nde yok | Ekranlar hiç kullanmadıkları metotlara bağlanırdı |
| **D** Bağımlılığın Tersi | Depo arayüzü `Domain`'de, uygulaması altyapıda | İş kuralları EF Core'a bağlanırdı |
| DRY | Satış özeti ayrı sayaç değil, sorgu | İki sayı birbirini tutmayabilirdi |
| KISS / YAGNI | 18 desen, mikroservis ve CQRS dışarıda | Çözdüğü sorundan büyük bir sistem olurdu |

## 8. Kalite ve refactoring

**Metrikler:** Maintainability Index (MI), cyclomatic complexity (CC), kalıtım derinliği (DIT) ve sınıf bağlaşımı. Microsoft'un kod metrikleri kütüphanesiyle (`Microsoft.CodeAnalysis.CodeMetrics`) `tools/MetrikOlcer` aracından alınır. Ölçüm yolu raporda yazılır.

**Refactoring örneği**

| Aşama | İçerik |
|---|---|
| Önce | `FiyatServisi.EnUygunFiyat` içinde bütün kurallar `if` zinciri olarak |
| Koku | Uzun metot, her kampanyada değişen sınıf (Divergent Change) |
| Teknik | Extract Method, ardından Replace Conditional with Polymorphism |
| Sonra | Aynı metot imzası, içeride Strategy |

- Önce sürümü gerçekten yazılıp commit'lenir, metrikleri o commit'te alınır.
- Metot imzası değişmediği için aynı testler iki sürümde de geçmelidir. Refactoring davranışı değiştirmez.
- Toplam sınıf sayısı artacaktır. Raporda toplam ile metot başına en yüksek değer birlikte verilir.

**Testler:** indirim sınırları (29/30 gün, 4/5 bilet), 20 durum-işlem birleşiminin tamamı, iadede 24 saat sınırı, bilet türü koşulları, hata veren dinleyici, yetki tablosu, aynı koltuğun iki kez satılamaması.

## 9. Değişim deneyi

2. bölüm "hangi değişiklik kolay olmalı?" diye sorar. Bu deney, tasarımın o değişiklikleri gerçekten kolaylaştırıp kolaylaştırmadığını ölçer.

**Soru:** Seçilen desenler, beklenen değişikliklerin mevcut koda dokunma miktarını azaltıyor mu?

### 9.1 Karşılaştırmalı deney (D1)

Aynı değişiklik, fiyat hesaplamanın desensiz ve Strategy'li sürümlerine ayrı ayrı uygulanır.

| | |
|---|---|
| **Değişiklik** | Son dakika indirimi: etkinliğe 3 günden az kaldıysa %30 |
| **Sabit tutulan** | Aynı kural, aynı testler, aynı ölçüm aracı, aynı geliştirici |
| **Karşılaştırılan** | `fiyat-once` ve `fiyat-sonra` etiketli iki sürüm |

| Ölçü | Nasıl alınır? |
|---|---|
| Değişen mevcut dosya sayısı | `git diff --stat` |
| Mevcut dosyalarda değişen satır | `git diff --numstat` |
| Eklenen yeni dosya ve satır | `git diff --numstat` |
| Metotta en yüksek CC, sınıf MI ve bağlaşım | `tools/MetrikOlcer` |

**Beklenti (deneyden önce yazıldı):** Strategy sürümünde değişen mevcut satır azalır, toplam eklenen satır ise artar. Desen işi azaltmaz, değişikliğin yerini mevcut koddan yeni koda taşır.

### 9.2 Etki incelemesi (D2, D3, D4, D6)

Bu desenlerin desensiz sürümü yazılmaz, bu yüzden karşılaştırma değil, etki incelemesi yapılır: hangi dosyalar değişti, satış kodu (`BiletServisi`) değişti mi?

| Senaryo | Uygulanan değişiklik |
|---|---|
| D2 | 24-72 saat arasında yarım iade |
| D3 | SMS bildirimi (projede kalır) |
| D4 | Davetiye türü |
| D6 | İptal yetkisini yalnızca bilet sahibine vermek |

D5 ayrıca denenmez, katman bağımlılık testleriyle denetlenir.

### 9.3 Geçerliliği sınırlayanlar

- Değişiklikleri tasarımı bilen kişi yapıyor. Dışarıdan biri için sonuç farklı olabilir.
- Senaryolar tasarımdan önce yazıldı ve desenler onlara göre seçildi. Beklenmeyen bir değişiklikte aynı sonuç garanti değildir.
- Tek ve küçük bir proje. Sonuç genellenemez, yalnızca bu tasarım için kanıttır.

Sonuç bir desenin aleyhine çıkarsa olduğu gibi raporlanır.

## 10. Bilinen sınırlılıklar

- Kullanıcı listeden seçilir, kimlik doğrulama yoktur.
- Olaylar bellekte yayınlanır. Uygulama kayıttan hemen sonra kapanırsa bildirim kaybolur, satış kaybolmaz.
- Grup indirimiyle alınan biletlerden biri iptal edilirse kalanların fiyatı yeniden hesaplanmaz.
- SQLite aynı anda tek yazma işlemi yapar. Bu ölçekte yeterlidir.
- Uygulama tek sunucuda çalışır. Birden çok sunucuda canlı koltuk planı için mesaj kuyruğu gerekir.

## 11. Yapım sırası

| # | Adım | Durum |
|---|---|---|
| 1 | Depo ve proje iskeleti | Tamam |
| 2 | Etkinlik, koltuk ve veritabanı | Tamam |
| 3 | Fiyat hesaplamanın desensiz sürümü, testleri ve "önce" metrikleri | Tamam |
| 4 | Strategy'ye refactoring, "sonra" metrikleri ve D1 deneyi | |
| 5 | Factory Method ile bilet türleri | |
| 6 | State ile yaşam döngüsü, iade ve süre dolması | |
| 7 | Bilet servisi, koltuk planı ekranı ve Observer | |
| 8 | Proxy ile yetki kontrolü ve kullanıcı seçimi | |
| 9 | Diğer ekranlar: biletlerim, giriş kontrolü, etkinlik açma, satış özeti | |
| 10 | D2, D3, D4 ve D6 etki incelemesi | |
| 11 | Son metrikler, rapor, demo videosu, sunum | |

**Zaman kalırsa:** iptalde bekleme listesine haber veren dinleyici, QR kodlu bilet.

## 12. Ders kılavuzuyla eşleme

### Değerlendirme ölçütleri

| Ölçüt | Puan | Bu projedeki karşılığı |
|---|---|---|
| Desen seçimi ve gerekçesi | 30 | Senaryolar (2), karar soruları (3), her desende alternatif ve bedel (5), kullanılmayanlar (6) |
| Tasarım ve UML doğruluğu | 20 | Sınıf, durum, sekans ve bileşen diyagramları; rol tabloları; kod bitince diyagramların kodla karşılaştırılması |
| Çalışan uygulama ve kod kalitesi | 20 | Tek komutla çalışma, testler, demo videosu |
| Kalite analizi ve refactoring | 15 | Metrikler ve refactoring (8), değişim deneyi (9) |
| Rapor yazımı ve düzeni | 15 | Aşağıdaki bölüm eşlemesi |

### Rapor bölümleri

| Raporun bölümü | Kaynağı |
|---|---|
| 0. Kapak ve özet | En son yazılır; kapakta depo bağlantısı, 150-250 kelime özet |
| 1. Giriş ve problem tanımı | Bölüm 1 (en fazla 1 sayfa) |
| 2. Gereksinimler ve değişim senaryoları | Bölüm 2 |
| 3. Mimari tasarım | Bölüm 4 |
| 4. Desenlerin kullanımı | Bölüm 5 ve 6, gerçek kod kesitleriyle |
| 5. Uygulama | README, proje yapısı, teknik kararlar |
| 6. Kalite değerlendirmesi | Bölüm 8 ve 9'un sonuçları |
| 7. Tartışma | Desenlerin bedelleri (5), deney sonuçları (9), sınırlılıklar (10) |
| 8. Sonuç ve gelecek çalışmalar | Zaman kalırsa listesi, 4.2'deki "ne zaman seçilirdi?" sütunu |
| 9. Kaynakça | Bölüm 13, IEEE stilinde |
| Ekler | Ekran görüntüleri, kurulum, yapay zekâ kullanım beyanı |

### Teslim listesi

- [ ] 12-20 sayfa PDF rapor
- [ ] README ve düzenli commit geçmişi olan GitHub deposu
- [ ] 3-5 dakikalık demo videosu
- [ ] Sunum

**Demoda gösterilecekler:** en avantajlı indirimin seçilmesi, iki pencerede canlı koltuk planı, geçersiz durum geçişinin reddi, yetkisiz işlemin engellenmesi, değişim deneyinin sonucu.

## 13. Kaynaklar

Temel kaynaklar:

- E. Gamma, R. Helm, R. Johnson, J. Vlissides, *Design Patterns: Elements of Reusable Object-Oriented Software*, 1994.
- M. Fowler, *Refactoring: Improving the Design of Existing Code*, 2. baskı, 2018.
- R. C. Martin, *Clean Architecture*, 2017.

Rapor yazılırken, tasarım desenlerinin bakım kolaylığına etkisini ölçen hakemli çalışmalar taranıp değişim deneyinin sonucuyla karşılaştırılacak.

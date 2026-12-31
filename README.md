# Etkinlik ve Bilet Yönetim Platformu

BLM7029 Tasarım Şablonları dersi projesi (Marmara Üniversitesi, 2026-2027 Güz).

Organizatörün etkinlik açtığı, katılımcının koltuk seçip bilet aldığı, kapı görevlisinin bileti okuttuğu bir web uygulaması.

> **Durum:** Etkinlik listesi çalışıyor, bilet işlemleri geliştiriliyor. Yapım sırası [tasarım planında](docs/tasarim-plani.md#11-yapım-sırası).

## Çalıştırma

Gereken: [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

```
dotnet run --project src/BiletPlatformu.Web
```

Ardından tarayıcıda http://localhost:5070 adresini açın.

Veritabanı ve örnek etkinlikler ilk açılışta oluşur. Örnek verileri yenilemek için `src/BiletPlatformu.Web/bilet.db` dosyasını silip uygulamayı yeniden başlatın.

## Testler

```
dotnet test
```

## Kod metrikleri

```
dotnet run --project tools/MetrikOlcer -- src/BiletPlatformu.Domain/BiletPlatformu.Domain.csproj
```

Kaydedilen ölçümler: [docs/olcumler](docs/olcumler)

## Mimari

Clean Architecture, bağımlılıklar iş kurallarına doğru:

| Proje | Sorumluluk |
|---|---|
| `BiletPlatformu.Domain` | İş kuralları ve depo arayüzleri |
| `BiletPlatformu.Application` | Kullanım senaryoları |
| `BiletPlatformu.Infrastructure` | Veritabanı ve bildirimler |
| `BiletPlatformu.Web` | Blazor arayüzü |
| `BiletPlatformu.Tests` | Birim testleri |

## Planlanan tasarım desenleri

| Desen | Çözdüğü problem |
|---|---|
| Strategy | Değişen fiyat ve indirim kuralları |
| State | Biletin yaşam döngüsü ve izinli geçişler |
| Observer | Satış ve iptal sonrası tepkiler |
| Factory Method | Farklı bilet türlerinin oluşturulması |
| Proxy | İşlemlerin role göre denetlenmesi |

Neden bu desenler, neden diğerleri değil: [docs/tasarim-plani.md](docs/tasarim-plani.md)

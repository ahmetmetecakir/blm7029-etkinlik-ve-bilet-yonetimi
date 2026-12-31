# Fiyat hesaplama: refactoring öncesi

- **Sürüm:** `fiyat-once` etiketi (`30165e8`)
- **Komut:** `dotnet run --project tools/MetrikOlcer -- src/BiletPlatformu.Domain/BiletPlatformu.Domain.csproj Fiyatlandirma`
- **Test:** fiyat hesaplama için 16, projede toplam 35; hepsi geçiyor

| Tür | MI | CC | En yüksek metot CC | DIT | Bağlaşım | Kaynak satırı |
|---|---|---|---|---|---|---|
| `FiyatBaglami` | 100 | 1 | 1 | 1 | 2 | 7 |
| `FiyatServisi` | 51 | 9 | 9 | 1 | 9 | 46 |
| `FiyatSonucu` | 100 | 1 | 1 | 1 | 1 | 2 |
| **Toplam (3 tür)** | | 11 | 9 | | | 55 |

MI: Maintainability Index, CC: cyclomatic complexity, DIT: kalıtım derinliği.

## Okuma

- `EnUygunFiyat` metodunun CC değeri 9: ikisi giriş kontrolü, altısı indirimler için sekiz koşul.
- Her indirim aynı dört adımı tekrarlıyor: koşula bak, hesapla, karşılaştır, sonucu değiştir. Bu bir tekrar kokusudur.
- Bu yapıda her yeni indirim metoda iki koşul daha ekler, yani CC her kampanyada 2 artar.
- MI 51, Visual Studio ölçeğinde hâlâ "iyi" sayılan aralıktadır (20-100). Kod bugün kötü değil. Refactoring'in gerekçesi bugünkü değer değil, D1 senaryosundaki büyüme.

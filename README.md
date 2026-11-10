# BİM 361 — Sanal Bellek Sayfa Değiştirme Simülatörü

C++17 ile FIFO, LRU, Optimal ve Clock algoritmalarını aynı sayfa referans dizisi üzerinde karşılaştırmayı amaçlayan ders projesi.

## Güncel durum — 10 Kasım 2026

**Ana dalda (`main`) çalışan sürüm:** Kubilay'ın `InputParser` modülü ve Ahmet Efe'nin 3 çerçeveli FIFO prototipi. Parser ve FIFO PR'ları (#1, #6), derleme/Windows çıktı filtreleme düzeltmesi (#12) birleştirildi.

| Bölüm | Durum |
|---|---|
| Girdi okuma ve doğrulama | Ana dalda çalışıyor. |
| FIFO | Ana dalda; sabit 3 çerçeve, adım çıktısı ve toplam fault mevcut. |
| Ortak Simulator ve modüler FIFO | PR #13'te hazır/test edildi; henüz ana dala alınmadı. |
| Ortak header iskeleti | Melikenur'un PR #11'i açık; PR #13 bu çalışmanın geçmişini ve uyarlamasını içeriyor. |
| Optimal | PR #10 açık; kendi testleri geçti, ana programa bağlı değil. |
| Clock | `feature/clock` dalında bağımsız prototip var; ortak programa bağlı değil. |
| LRU | İncelenen uzak dallarda uygulama bulunmadı; görev #7 açık. |
| Dört algoritma karşılaştırması, grafikler ve final raporu | Henüz tamamlanmadı. |

PR #13 açık kaldığı sürece aşağıdaki ana dal ve PR #13 komutları birbirinin yerine kullanılmamalıdır. Takvimde bir haftanın geçmiş olması, o işin tamamlandığını göstermez.

## Amaç

Bellek doluyken hangi sayfanın çıkarılacağına karar veren yöntemlerin page fault ve hit sayılarını karşılaştırmak; FIFO üzerinde Belady anomalisini göstermek. Bu bir algoritma simülasyonudur; gerçek disk erişim süresi veya işletim sistemi başarımı ölçümü henüz yapılmaz.

## Gereksinimler

- C++17 destekleyen `g++` veya `clang++`.
- GNU Make; Makefile'daki `rm` komutu için POSIX araçları. Windows'ta MSYS2 kullanılabilir.
- Komutları depo kökünde çalıştırın. Derleyici çalışma zamanı kütüphaneleri de PATH üzerinde bulunmalıdır.

## Ana dalı derleme ve çalıştırma

```bash
make clean
make
./simulator
./simulator data/sample20.txt
```

Windows PowerShell'de çalıştırma:

```powershell
.\simulator.exe
.\simulator.exe data/sample20.txt
```

Ana dal için Make kullanmadan derleme:

```bash
g++ -std=c++17 -Wall -Wextra -Iinclude src/main.cpp src/input_parser.cpp -o simulator
```

Ana dal yalnızca isteğe bağlı dosya yolunu alır. Çerçeve sayısı **3** olarak sabittir; algoritma FIFO'dur.

## PR #13 sürümünün kullanımı — henüz main'de değil

Bu komutlar yalnızca `codex/ortak-simulator-yapisi` dalında veya PR #13 birleştirildikten sonra geçerlidir:

```bash
make clean
make test
./simulator data/input.txt 3 fifo
./simulator data/input.txt 4 fifo
```

Bu sürümde `main` parametreleri okur, `Simulator` çalışmayı yönetir, `FIFOReplacer` sayfa değiştirme kararını verir. Çerçeve sayısı pozitif tam sayı olmalıdır. Şimdilik yalnızca `fifo` seçilebilir; LRU, Optimal ve Clock seçimi hazır değildir.

PR #13 için doğrudan derleme:

```bash
g++ -std=c++17 -Wall -Wextra -Iinclude src/main.cpp src/input_parser.cpp src/fifo.cpp src/simulator.cpp -o simulator
```

## Girdi ve beklenen sonuçlar

Girdi, boşluk, sekme, yeni satır veya virgülle ayrılmış negatif olmayan `int` sayfa numaralarıdır. Boş girdi, negatif sayılar, geçersiz karakterler, sayı taşması ve açılamayan dosya hata üretir.

| Dosya | Referans sayısı | FIFO: 3 çerçevede fault / hit |
|---|---|---|
| `data/input.txt` | 12 — Belady dizisi | 9 / 3 |
| `data/sample20.txt` | 20 — ikinci örnek | 15 / 5 |

Ana dalda yalnızca toplam fault yazdırılır; tabloda hit değeri toplam referans eksi fault olarak hesaplanır. PR #13 toplam hit değerini de yazdırır.

Belady girdisi:

```text
1 2 3 4 1 2 5 1 2 3 4 5
```

Ana dal çıktısından kesit (`...` ara adımları temsil eder):

```text
Basariyla okunan sayfa adedi: 12
[Adım 1] Gelen: 1 | Çerçeveler: [1, -, -] | Durum: FAULT
...
Toplam sayfa hatası: 9
```

FIFO için 4 çerçevede 10 fault / 2 hit sonucu PR #13 testlerinde doğrulandı. Ana dalda çerçeve sayısı değiştirilemediğinden bu deney henüz ana dalın komut satırından gösterilemez.

## Mimari ve veri yapıları

Ortak algoritma arayüzünün gerçek isimleri `access_page(page_id)`, `get_page_faults()` ve `get_page_hits()` şeklindedir. Optimal bu arayüzü kullanır. FIFO ana dalda henüz `main.cpp` içindedir; PR #13'te arayüze taşınmıştır.

FIFO'nun mevcut uygulaması dizi ve dairesel kurban indisi kullanır; `std::queue` kullanmaz. LRU için liste/hash veya zaman damgası yaklaşımı uygulama sahibi tarafından netleştirilecektir. Optimal gelecekteki referansları tarar; Clock dairesel indis ve referans biti kullanır.

PR #13'te tek bellek modeli `Frame`, algoritmaların tabanı `PageReplacer`, yönetici `Simulator` olarak ayrılmıştır. Bu düzenin ana dala alındığı henüz varsayılmamalıdır.

## Deneyler ve kalan işler

- FIFO'nun 3 ve 4 çerçevedeki Belady sonuçlarını tek demo içinde göstermek.
- Dört algoritmayı aynı girdi ve çerçeve sayısıyla, her biri boş bellekten başlayarak çalıştırmak.
- Hit/fault sayıları ve oranlarını karşılaştırmak.
- 1–7 çerçeve deneylerini yapıp sonuçları tablo ve grafiklerle raporlamak.
- Teknik raporu, akış şemalarını ve canlı demo hazırlığını tamamlamak.

[Analiz](docs/ANALYSIS.md), [haftalık hedefler](docs/SCHEDULE.md), [görevlerin gerçekleşen durumu](docs/TASK_STATUS.md).

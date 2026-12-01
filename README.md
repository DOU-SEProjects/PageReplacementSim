# BİM 361 — Sanal Bellek Sayfa Değiştirme Simülatörü

C++17 ile FIFO, LRU, Optimal ve Clock algoritmalarını aynı sayfa referans dizisi üzerinde karşılaştırmayı amaçlayan ders projesi.

## Güncel durum — 10 Kasım 2026

**Bu sürüm:** InputParser, ortak PageReplacer arayüzü, Simulator yöneticisi, modüler FIFO, OPT ve Clock. Parser/FIFO (#1, #6), derleme düzeltmesi (#12), belgeler (#14) ve ortak yapı (#13) önceki çalışmaları içerir. Melikenur'un header çalışmasının geçmişi (#11) ortak yapıya dahil edildi.

| Bölüm | Durum |
|---|---|
| Girdi okuma ve doğrulama | Ana dalda çalışıyor. |
| FIFO | Ana dalda; varsayılan 3 çerçeve, değiştirilebilir çerçeve sayısı, adım çıktısı ve hit/fault özeti mevcut. |
| Ortak Simulator ve modüler FIFO | PR #13 birleşti; ana dalda çalışıyor ve test edildi. |
| Ortak header iskeleti | PR #11'in geçmişi PR #13 ile korundu; PR #11 GitHub'da birleşmiş durumda. |
| Optimal | Ortak simülatöre bağlı; CLI'da `opt` ile seçilebilir (#10). |
| Clock | Bu çalışma sürümünde ortak arayüz ve Simulator üzerinden `clock` seçimiyle çalışıyor; henüz main'e gönderilmedi. |
| LRU | İncelenen uzak dallarda uygulama bulunmadı; görev #7 açık. |
| Dört algoritma karşılaştırması, grafikler ve final raporu | Henüz tamamlanmadı. |

Aşağıdaki komutlar bu sürüm içindir. Takvimde bir haftanın geçmiş olması, o işin tamamlandığını göstermez.

## Görselleştirici (WPF)

`gui/` klasöründe dört algoritmayı adım adım gösteren, karşılaştıran ve Belady anomalisini işaretleyen bir Windows arayüzü vardır. Arayüz, derlenmiş `simulator.exe` ile her adımı karşılaştırarak C++ sonuçlarıyla aynı olduğunu doğrular.

```powershell
dotnet run --project gui/PageReplacementSim.Gui
dotnet run --project gui/PageReplacementSim.Tests
```

Ayrıntılar, kısayollar ve sunum akışı: [docs/gui-demo.md](docs/gui-demo.md).

## Amaç

Bellek doluyken hangi sayfanın çıkarılacağına karar veren yöntemlerin page fault ve hit sayılarını karşılaştırmak; FIFO üzerinde Belady anomalisini göstermek. Bu bir algoritma simülasyonudur; gerçek disk erişim süresi veya işletim sistemi başarımı ölçümü henüz yapılmaz.

## Gereksinimler

- C++17 destekleyen `g++` veya `clang++`.
- GNU Make; Makefile'daki `rm` komutu için POSIX araçları. Windows'ta MSYS2 kullanılabilir.
- Komutları depo kökünde çalıştırın. Derleyici çalışma zamanı kütüphaneleri de PATH üzerinde bulunmalıdır.

## Derleme ve çalıştırma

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

Make kullanmadan derleme:

```bash
g++ -std=c++17 -Wall -Wextra -Iinclude src/main.cpp src/input_parser.cpp src/fifo.cpp src/simulator.cpp src/optimal.cpp src/clock.cpp -o simulator
```

Kullanım: `simulator [dosya] [çerçeve_sayısı] [fifo|opt|clock]`. Varsayılan dosya `data/input.txt`, çerçeve sayısı **3**, algoritma **fifo** değerindedir.

## Testler ve çerçeve seçimi

Ortak yapı PR #13 ile ana dala alındı. Testleri ve farklı çerçeve sayılarını şu şekilde çalıştırabilirsiniz:

```bash
make clean
make test
./simulator data/input.txt 3 fifo
./simulator data/input.txt 4 fifo
./simulator data/input.txt 3 opt
./simulator data/input.txt 4 opt
./simulator data/sample20.txt 3 opt
./simulator data/input.txt 3 clock
./simulator data/input.txt 4 clock
```

Bu sürümde `main` parametreleri okur, `Simulator` çalışmayı ve adım çıktısını yönetir, seçilen algoritma sayfa değiştirme kararını verir. Çerçeve sayısı pozitif tam sayı olmalıdır. OPT, Belady dizisinde 3 ve 4 çerçeve için sırasıyla 7 ve 6, `data/sample20.txt` için 3 çerçevede 9 sayfa hatası verir. Clock da ortak yöneticiye bağlıdır; LRU henüz bağlı değildir.

## Girdi ve beklenen sonuçlar

Girdi, boşluk, sekme, yeni satır veya virgülle ayrılmış negatif olmayan `int` sayfa numaralarıdır. Boş girdi, negatif sayılar, geçersiz karakterler, sayı taşması ve açılamayan dosya hata üretir.

| Dosya | Referans sayısı | FIFO: 3 çerçevede fault / hit |
|---|---|---|
| `data/input.txt` | 12 — Belady dizisi | 9 / 3 |
| `data/sample20.txt` | 20 — ikinci örnek | 15 / 5 |

Ana dal toplam hit ve fault değerlerini ayrı yazdırır. Her erişim bu sayaçlardan yalnızca birini artırır.

Belady girdisi:

```text
1 2 3 4 1 2 5 1 2 3 4 5
```

Ana dal çıktısından kesit (`...` ara adımları temsil eder):

```text
Basariyla okunan sayfa adedi: 12
[Adım 1] Gelen: 1 | Çerçeveler: [1, -, -] | Durum: FAULT
...
Toplam sayfa isabeti: 3
Toplam sayfa hatası: 9
```

FIFO için 4 çerçevede 10 fault / 2 hit sonucu testlerle doğrulandı; ana dalda `./simulator data/input.txt 4 fifo` komutuyla gösterilebilir.

## Mimari ve veri yapıları

Ortak algoritma arayüzünün gerçek isimleri `access_page(page_id)`, `get_page_faults()` ve `get_page_hits()` şeklindedir. Optimal bu arayüzü kullanır. FIFO ana dalda `src/fifo.cpp` içindedir ve bu arayüzü kullanır.

FIFO'nun mevcut uygulaması dizi ve dairesel kurban indisi kullanır; `std::queue` kullanmaz. LRU için liste/hash veya zaman damgası yaklaşımı uygulama sahibi tarafından netleştirilecektir. Optimal gelecekteki referansları tarar; Clock dairesel indis ve referans biti kullanır.

Ana dalda tek bellek modeli `Frame`, algoritmaların tabanı `PageReplacer`, yönetici `Simulator` olarak ayrılmıştır.

## Deneyler ve kalan işler

- Doğrulanan FIFO 3/4 çerçeve sonuçlarını canlı demo senaryosuna dahil etmek.
- Dört algoritmayı aynı girdi ve çerçeve sayısıyla, her biri boş bellekten başlayarak çalıştırmak.
- Hit/fault sayıları ve oranlarını karşılaştırmak.
- 1–7 çerçeve deneylerini yapıp sonuçları tablo ve grafiklerle raporlamak.
- Teknik raporu, akış şemalarını ve canlı demo hazırlığını tamamlamak.

[Analiz](docs/ANALYSIS.md), [haftalık hedefler ve görev dağılımı](docs/SCHEDULE.md).

## Clock bağlantısının doğrulanması

`ClockReplacer` ortak `Frame` ve sayaçları kullanır; kendine ait `main()` veya ikinci bir çıktı döngüsü yoktur. Hit sırasında referans biti 1 yapılır; tahliyede 1 bitleri temizlenir, ilk 0 bitli çerçeve seçilir ve ibre ilerletilir.

`make test`, mevcut FIFO/OPT testlerine ek olarak tek çerçeve, ikinci şans, tüm bitlerin temizlenmesi, ibrenin dönmesi, negatif sayfa ve geçersiz kapasite durumlarını kontrol eder. Clock, 21.844 küçük dizi/kapasite kombinasyonunda bağımsız ikinci şans kuyruğuyla karşılaştırılır. Bağımsız prototipin 10 referanslık örneği 7 fault / 3 hit verir. Bu doğrulama dört algoritmanın tamamlandığı anlamına gelmez; LRU ve toplu karşılaştırma ayrı görevlerdir.

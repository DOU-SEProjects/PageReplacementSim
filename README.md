# BIM 361 — Sanal Bellek Sayfa Değiştirme Simülatörü
### Virtual Memory Page Replacement Simulator & Ampirik Başarım Analizi

> [!NOTE]
> **Proje Durumu:** Bu depo şu anda **1. Ara Değerlendirme (Sprint 1)** aşamasındadır. Çekirdek girdi işleme modülü (`InputParser`) ve FIFO kavram kanıtı (PoC) tamamlanmıştır. Diğer algoritmaların entegrasyonu ve geliştirme süreci aktif olarak devam etmektedir.

---

## 📌 1. Projenin Amacı ve Motivasyonu (Neyi, Neden Yapıyoruz?)

Modern işletim sistemlerinde fiziksel bellek (RAM) sınırlı bir kaynaktır; buna karşılık çalışan süreçlerin (process) ihtiyaç duyduğu adres alanı genellikle fiziksel bellek boyutunu aşar. İşletim sistemleri bu sorunu **Sanal Bellek (Virtual Memory)** ve **Sayfalama (Paging)** mimarisiyle çözer. Bir sürecin erişmek istediği mantıksal sayfa o an fiziksel çerçevelerde (page frames) bulunamadığında bir **Sayfa Hatası (Page Fault)** donanım kesmesi meydana gelir. Bu durumda işletim sistemi ikincil depolamadan (disk/SSD) ilgili sayfayı belleğe getirmek zorundadır.

Fiziksel bellek çerçeveleri tamamen doluysa, yeni sayfaya yer açabilmek için mevcut sayfalardan birinin bellekten tahliye edilmesi (eviction / page replacement) gerekir. İkincil depolamaya erişim, RAM erişimine kıyasla binlerce kat daha yavaş olduğundan, **hangi sayfanın kurban (victim) seçileceği kararı sistemin genel başarımını (throughput) ve işlemci verimliliğini doğrudan belirler.** Hatalı bir sayfa değiştirme stratejisi, sistemin sürekli sayfa takasıyla meşgul olduğu **Thrashing (Çırpınma)** durumuna yol açabilir.

---

## ✨ Kapsam ve Temel Özellikler

* **4 Temel Algoritma:** FIFO, LRU, Optimal (OPT) ve Clock (Second Chance) algoritmalarının modellenmesi hedeflenmektedir.
* **Modüler ve OOP Mimari:** Tüm algoritmaların ortak bir soyut arayüzden (`PageReplacer`) türetileceği, genişletilebilir bir tasarım.
* **Gelişmiş Girdi İşleme (I/O Parser):** Farklı ayraçları (boşluk, tab, yeni satır, virgül) destekleyen, hatalı girdi ve taşmaları denetleyen ayrıştırıcı modül tamamlanmıştır.
* **Sprint 1 FIFO Doğrulaması:** 3 bellek çerçevesi üzerinde çalışan ilk FIFO çekirdeği ve adım adım konsol izleme (trace) motoru devrededir.
* **Adil Karşılaştırma Ortamı:** Algoritmaların birebir aynı referans dizisi ve aynı çerçeve kapasitesi altında koşturulması planlanmaktadır.
* **Belady Anomalisi Analizi:** FIFO üzerinde bellek çerçeve sayısı arttığında sayfa hatasının da artabildiği anomali durumu incelenecektir.

---

## 🧠 2. İncelenen Sayfa Değiştirme Algoritmaları

| Algoritma | Etiket | Çalışma Mantığı |
|---|---|---|
| **FIFO** (First-In, First-Out) | Anomali Riski | Belleğe ilk yüklenen (en eski) sayfayı ilk kurban olarak seçer; kuyruk (queue) yapısıyla çalışır. Gerçeklenmesi en basit algoritmadır; çerçeve sayısı artırıldığında ortaya çıkabilen **Belady Anomalisi** bu algoritma üzerinde gözlemlenecektir. |
| **LRU** (Least Recently Used) | Yığıt Özelliği | Zamansal yerellik (temporal locality) ilkesine dayanır; geçmişe bakar ve en uzun süredir erişilmemiş sayfayı tahliye eder. Yüksek başarım sunar ancak her erişimde güncelleme gerektirdiğinden donanımsal yükü incelenecektir. |
| **Optimal** (OPT / Belady's Min) | Teorik Tavan | Geleceğe bakar; ilerleyen süreçte en uzun süre kullanılmayacak sayfayı kurban seçer. Geleceği bilmeyi gerektirdiğinden genel amaçlı sistemlerde uygulanamaz; diğer algoritmaların başarımını ölçmek için **teorik üst sınır (benchmark)** olarak kullanılır. |
| **Clock** (Second Chance) | Pratik Standart | Dairesel bir liste ve sayfaların durumunu takip eden 1 bitlik referans biti (`R-bit`) kullanır. FIFO'nun sadeliği ile LRU'nun başarımını dengeler. Modern işletim sistemlerinde donanım desteğiyle en yaygın kullanılan mekanizmadır. |

---

## ⚙️ 3. Sistem Gereksinimleri, Derleme ve Çalıştırma (Usage)

Proje standart **C++17** özellikleri kullanılarak geliştirilmektedir.

* **Derleyici:** `g++` (GCC 9+) veya `clang++`
* **Otomasyon Aracı:** GNU `make` (v4.0+)

### Derleme

Makefile ile otomatik derleme (`simulator` ikili dosyasını üretir):

```bash
make
```

Makefile olmadan doğrudan derleme komutu (mevcut kaynak dosyaları):

```bash
g++ -std=c++17 -Wall -Wextra -Iinclude src/main.cpp src/input_parser.cpp -o simulator
```

### Çalıştırma

Varsayılan girdi dosyası (`data/input.txt`) ile çalıştırma:

```bash
./simulator
```

İsteğe bağlı olarak harici dosya yolu belirterek çalıştırma:

```bash
./simulator data/input.txt
```

> **Not:** `[dosya_yolu]` opsiyonel bir parametredir. Belirtilmezse varsayılan olarak `data/input.txt` okunur. Sprint 1 PoC aşamasında bellek çerçeve boyutu çekirdekte **3** olarak simüle edilmektedir.

---

## 📥 4. Girdi Formatı ve Doğrulanan Konsol Çıktısı (Sprint 1 PoC)

Girdi dosyası (`data/input.txt`), sayfa numaralarını boşluk, sekme, yeni satır veya virgülle ayrılmış tam sayılar biçiminde içerir.

Örnek girdi:

```text
7 0 1 2 0 3 0 4 2 3 0 3 2 1 2 0 1 7 0 1
```

Örnek konsol çıktısı:

```text
=====================================================
 BIM 361 - Sayfa Degistirme Simulatoru (Sprint 1)
=====================================================
[+] Girdi dosyasi okundu: data/input.txt
[+] Bellek cerceve sayisi: 3

Adim 01 | Gelen: 7 | Bellek: [ 7, -, -] | FAULT
Adim 02 | Gelen: 0 | Bellek: [ 7, 0, -] | FAULT
Adim 03 | Gelen: 1 | Bellek: [ 7, 0, 1] | FAULT
Adim 04 | Gelen: 2 | Bellek: [ 2, 0, 1] | FAULT (7 cikarildi)
Adim 05 | Gelen: 0 | Bellek: [ 2, 0, 1] | HIT
Adim 06 | Gelen: 3 | Bellek: [ 2, 3, 1] | FAULT (0 cikarildi)
...
-----------------------------------------------------
Simulasyon Tamamlandi.
Toplam Sayfa Hatasi: 15 | Toplam Sayfa Isabeti: 5
=====================================================
```

---

## 🏗️ 5. Mimari Tasarım ve Planlanan Veri Yapıları

Tüm algoritmalar ortak bir soyut sınıftan (`PageReplacer`: `access(page)`, `faults()`, `hits()`) türetilecek şekilde tasarlanmıştır.

| Algoritma | Modellenen Veri Yapısı | Mimari Karar / Gerçekleme Yaklaşımı |
|---|---|---|
| **FIFO** | Kuyruk (`std::queue`) | Geliş sırasını izler; ilk yüklenen sayfayı doğrudan tahliye eder. |
| **LRU** | Çift yönlü liste (`std::list`) + `std::unordered_map` | O(1) erişimle sayfayı başa taşır, kuyruktaki en eskiyi kurban seçer. |
| **Optimal** | İleriye dönük referans dizisi tarayıcısı | Gelecekteki erişimleri tarayarak en geç gerekecek sayfayı belirler. |
| **Clock** | Dairesel dizi + R-bit + saat ibresi | İbrenin gösterdiği sayfada biti 1 ise 0 yapar; 0 ise tahliye eder. |

---

## 🔬 6. Planlanan Deneyler: Belady Anomalisi ve Parametrik Analiz

### Deney 1 — Belady Anomalisi Doğrulaması

Klasik referans dizisi (`1 2 3 4 1 2 5 1 2 3 4 5`) üzerinde 3 ve 4 çerçeve durumları kıyaslanacaktır:

| Çerçeve Sayısı | FIFO Hata Sayısı | LRU Hata Sayısı | OPT Hata Sayısı | Teorik Değerlendirme |
|---|---|---|---|---|
| 3 Çerçeve | 9 | 10 | 7 | Standart başlangıç referans değeri |
| 4 Çerçeve | 10 (Artış!) | 8 (Azalış) | 6 (Azalış) | FIFO'da Belady Anomalisi beklenir |

### Deney 2 — Parametrik Çerçeve Analizi

Çerçeve sayısı 1'den 7'ye kadar kademeli olarak artırılarak, dört algoritmanın ürettiği sayfa hatası sayıları ve isabet oranlarının başarım eğrileri karşılaştırılacaktır.

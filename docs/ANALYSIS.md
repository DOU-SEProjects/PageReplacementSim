# Gereksinim Analizi ve Algoritma Notları

Bu doküman hedef gereksinimleri ve algoritmaların teorik arka planını içerir. Gereksinimlerin listelenmesi, hepsinin uygulandığı anlamına gelmez. Güncel uygulama durumu README'de, kişi bazlı işler GitHub Issues üzerinde izlenir.

---

## 1. Yazılım Gereksinim Analizi

### 1.1. Fonksiyonel Gereksinimler (Functional Requirements)
* **FR-01 (Girdi İşleme):** Sistem, disk üzerindeki bir metin dosyasından (`data/input.txt`) sayfa referans dizisini (page reference string) sıralı biçimde okuyabilmelidir.
* **FR-02 (Çerçeve Boyutu Esnekliği):** Simülasyon çekirdeği, farklı fiziksel bellek çerçeve sayıları (örn. 3, 4, 5 frame) ile dinamik olarak çalıştırılabilmelidir.
* **FR-03 (Algoritma Desteği):** Sistem; FIFO, LRU, Optimal ve Clock (İkinci Şans) algoritmalarını aynı girdi üzerinde bağımsız koşturabilmelidir.
* **FR-04 (Hata ve İsabet Takibi):** Her sayfa erişiminde Sayfa Hatası (Page Fault) ve Sayfa İsabeti (Page Hit) sayıları doğru hesaplanmalıdır.
* **FR-05 (Anomali Kanıtı):** Sistem, Belady anomalisini (FIFO altında çerçeve artışına rağmen artan hata sayısı) somut olarak raporlayabilmelidir.

### 1.2. Fonksiyonel Olmayan Gereksinimler (Non-Functional Requirements)
* **NFR-01 (Performans):** Simülatör C++17 standartlarında geliştirilmeli; standart kütüphane (`STL`) veri yapıları ile minimum bellek ayak izi bırakmalıdır.
* **NFR-02 (Taşınabilirlik ve Derleme):** Proje, kök dizinde yer alan `Makefile` ile harici bir IDE bağımlılığı olmadan GNU/Linux ve POSIX terminal ortamlarında tek komutla (`make`) derlenebilmelidir.
* **NFR-03 (Genişletilebilirlik):** Tüm algoritmalar ortak bir `PageReplacer` arayüzünden türetilerek modüler bir nesne yönelimli mimari kurulmalıdır.

---

## 2. Mimari Akış ve Bileşen Hiyerarşisi

Ortak yönetici PR #13 ile ana dala alındı. Ana dalda InputParser → Simulator → FIFOReplacer akışı çalışır. Aşağıdaki çizimde LRU, Optimal, Clock ve grafik/rapor bağlantıları hedef kapsamı gösterir; henüz ortak programa dahil değildir:

```text
[ data/input.txt ]
        │
        ▼
[ main → InputParser → Simulator ]  ── (Sayfa referans dizisi sırayla işlenir)
        │
        ▼
┌────────────────────────────────────────────────────────┐
│            include/page_replacement.h                 │
│         (Ortak Arayüz: PageReplacer Sınıfı)            │
└────────────────────────────────────────────────────────┘
        │
        ├──► FIFO Replacer     (Ahmet Efe)
        ├──► LRU Replacer      (Melikenur)
        ├──► Optimal Replacer  (Kubilay)
        └──► Clock Replacer    (Sudenur)
        │
        ▼
[ Çıktı & Raporlama ] ──► (Fault Oranları, Trace Kayıtları, Grafik Analizleri)
```

## 3. Ekip Literatür Taraması ve Teorik Arka Plan

Sprint 1 kapsamında ekip üyeleri, simülatöre dahil edilecek algoritmaların teorik temellerini, çalışma zamanı karmaşıklıklarını, donanım gereksinimlerini ve literatürdeki yerlerini araştırmıştır.

### 3.1. Clock (İkinci Şans) Algoritması — Sudenur
* **Literatür Özeti:** F. J. Corbató tarafından Multics projesinde geliştirilen Clock algoritması, FIFO kuyruk mantığı ile LRU başarımını düşük donanım maliyetiyle birleştiren bir yaklaşımdır.
* **Çalışma Prensibi:** Bellek çerçeveleri dairesel bir liste (ring buffer) olarak modellenir ve bir gösterge (pointer/hand) çerçeveleri sırayla tarar. Her çerçevenin 1 bitlik bir kullanım/referans biti (`reference bit`) bulunur.
  * Bir sayfaya erişildiğinde biti `1` yapılır.
  * Sayfa tahliyesi gerektiğinde gösterge ilerler: Eğer bit `1` ise, sayfaya "ikinci bir şans" verilerek bit `0` yapılır ve gösterge bir sonraki çerçeveye geçer.
  * Biti `0` olan ilk sayfa kurban (victim) seçilerek bellekten atılır ve yeni sayfa buraya yüklenir.
* **Karmaşıklık ve Maliyet:** En kötü durumda tüm bitler `1` ise liste tam bir tur döner ($O(F)$), kurban taraması referans bitlerinin durumuna bağlıdır. Mevcut prototipte hit araması da çerçeveleri taradığı için bir erişim O(F) süre alır. Saf LRU gibi pahalı donanım sayaçları veya çift yönlü bağlı liste güncellemesi gerektirmez; tek bir bitlik donanım desteği yeterlidir.

### 3.2. LRU (Least Recently Used) Algoritması — Melikenur
* **Literatür Özeti:** Sayfa erişimlerindeki zamansal yerellik (temporal locality) prensibine dayanır. Bellekte en uzun süredir erişilmeyen sayfanın yakın gelecekte de talep edilme olasılığının en düşük olduğu varsayımını kabul eder.
* **Çalışma Prensibi:** Her sayfa erişiminde sistem zamanı damgası (timestamp) veya bir yığın (stack) mekanizması güncellenir. Bir sayfa talep edildiğinde listenin en başına taşınır; tahliye gerektiğinde en arkadaki (en eski erişilen) eleman bellekten çıkarılır.
* **Teorik Önemi:** LRU bir "Stack Algoritması" (Mattson et al., 1970) sınıfına dahildir. Bu özelliği sayesinde bellek çerçeve sayısı artırıldığında sayfa hatası sayısının artmayacağı matematiksel olarak kanıtlanmıştır; yani **Belady anomalisine karşı kesinlikle bağışıktır**.

### 3.3. Optimal (MIN / Belady) Algoritması — Kubilay
* **Literatür Özeti:** L. A. Belady tarafından 1966 yılında ortaya atılan bu algoritma, teorik olarak sabit çerçeve boyutunda elde edilebilecek minimum sayfa hatası (page fault) sayısını üretir.
* **Çalışma Prensibi:** Bellek doluyken yeni bir sayfa geldiğinde, gelecekteki referans dizisi taranır. Gelecekte en uzun süre kullanılmayacak (veya bir daha hiç talep edilmeyecek) olan sayfa kurban seçilir.
* **Uygulama Amacı:** İşletim sistemleri çalışma anında gelecekte hangi sayfaların talep edileceğini bilemeyeceği için pratikte genel amaçlı OS çekirdeklerinde doğrudan uygulanamaz. Ancak simülatör projelerinde diğer algoritmaların başarımını (heuristics) kıyaslamak için sayfa hatası sayısında alt sınır (benchmark/oracle) olarak kullanılır.

### 3.4. FIFO (First-In-First-Out) Algoritması — Ahmet Efe
* **Literatür Özeti:** Sanal bellek yönetiminde tasarlanan en ilkel tahliye yöntemidir. Belleğe ilk yüklenen sayfanın ilk tahliye edileceği varsayımına dayanır.
* **Çalışma Prensibi ve Anomali:** Bir FIFO kuyruğu mantığıyla çalışır ($O(1)$ tahliye süresi). Sayfanın ne sıklıkla veya en son ne zaman kullanıldığına bakmaz.
* **Belady Anomalisi (1969):** Normal şartlarda çerçeve sayısı arttıkça hata sayısının düşmesi beklenirken, belirli referans dizilerinde (örn: `1 2 3 4 1 2 5 1 2 3 4 5`) çerçeve sayısı 3'ten 4'e çıkarıldığında sayfa hatası sayısı 9'dan 10'a yükselir. Ahmet Efe'nin PoC aşamasındaki temel görevi bu anomalinin simülatör üzerinde somut olarak gözlemlenmesini sağlamaktır.

---

## 4. Karmaşıklık ve karşılaştırma

F: çerçeve sayısı, R: kalan referans sayısı. Aşağıdaki maliyetler bir sayfa erişimi içindir; tüm diziyi çalıştırma maliyeti değildir. Konsola yazdırma maliyeti ayrıca değerlendirilmelidir.

| Algoritma | Uygulama / yaklaşım | Erişim maliyeti | Belady anomalisi |
|---|---|---|---|
| FIFO | Mevcut dizi taraması + dairesel kurban indisi | Hit araması O(F); dolu bellekte kurban indisi güncelleme O(1) | Oluşabilir. |
| LRU | Henüz entegre değil; liste + hash kullanılırsa beklenen O(1), dizi taraması kullanılırsa O(F) | Seçilecek uygulamaya bağlı | Doğru LRU'da çerçeve artışı fault sayısını artırmaz. |
| Clock | Bağımsız prototipte hit araması ve referans biti taraması | O(F) | LRU'nun stack garantisine sahip olduğu varsayılamaz. |
| Optimal | Mevcut geleceğe tarama uygulaması | Hit O(F); dolu bellekte en kötü O(F × R) | Minimum fault için teorik karşılaştırma sınırı. |

Clock için önceki “referans biti olduğu için anomali olmaz” ifadesi kaldırıldı. Algoritma sonuçları belirli referans dizileri üzerinde ölçülmelidir; her girdide Clock'un LRU kadar iyi sonuç vereceği garanti edilmez.

Teorik başvuru: [OSTEP, Beyond Physical Memory: Policies](https://pages.cs.wisc.edu/~remzi/OSTEP/vm-beyondphys-policy.pdf). Bu ders kaynağı algoritma mantıkları içindir; projenin test sonuçlarının yerine geçmez.

---
## 5. Sprint 1 Çıktıları ve Doğrulama

* Ortak veri yapısı (`Frame`) ve arayüz sınıfı (`PageReplacer`) `include/page_replacement.h` altında tanımlandı.
* Belady anomalisini tetikleyen 12 elemanlı referans dizisi (`data/input.txt`) hazırlandı.
* Ana dalda parser, ortak yönetici ve modüler FIFO çalışır. GNU Make ile temiz derleme ve testler geçti. Varsayılan çerçeve sayısı 3'tür; komut satırından değiştirilebilir. Belady dizisinde 3 çerçevede 9, 4 çerçevede 10 fault doğrulandı.

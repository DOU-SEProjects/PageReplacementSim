## 📅 10 Haftalık Proje Takvimi ve Yol Haritası

Bu liste başlangıçta belirlenen hedef takvimdir; tamamlanma kaydı değildir. Güncel uygulama durumu README'de, kişi bazlı işler GitHub Issues üzerinde izlenir. Ana dal ile açık PR kapsamları ayrı izlenir. Ortak yapı PR #13 ile ana dala alındı; FIFO dinamik çerçeve seçimi ve ortak testler artık main'de. Diğer algoritmaların bağlantıları henüz tamamlanmadı. 11 Kasım ara sunumu için çalışan çekirdek, modül entegrasyonu, temel metrikler ve bireysel Git katkısı gösterilecektir; dört algoritmanın birlikte çalıştığı henüz iddia edilmez.

- **1. Hafta (14 Eylül - 20 Eylül): Grup Oluşumu, Konu Seçimi ve Repo Kurulumu**
  - 4 kişilik ekibin kurulması ve BİM 361 Sayfa Değiştirme Simülatörü konusunun belirlenmesi.
  - Ortak GitHub reposunun açılması ve branch kurallarının netleştirilmesi.
  - Proje yol haritası ve geliştirme ortamı standartlarının kararlaştırılması.

- **2. Hafta (21 Eylül - 27 Eylül): Algoritma Analizi ve Akış Şemaları**
  - 4 algoritmanın (FIFO, LRU, Clock, Optimal) karar mantıklarının incelenmesi.
  - Temel karar akış şemalarının (Flowchart) çıkarılması: Hit/Fault kontrolü, kurban sayfa seçimi ve Clock referans biti taraması.
  - Sayfa hatası ve çerçeve yönetimi kavramsal sınırlarının belirlenmesi.

- **3. Hafta (28 Eylül - 4 Ekim): Veri Yapıları, Optimal Arayüz Tasarımı ve Rapor İskeleti**
  - Çekirdek veri yapılarının (PageReplacer, Frame) ve ortak arayüzün modellenmesi.
  - Optimal algoritmasının geleceğe dönük referans dizisini toplu okuyabilmesi için gerekli arayüz fonksiyonlarının tasarlanması.
  - `README.md` dosyasının açılması ve `docs/report_draft.md` teknik rapor iskeletinin oluşturularak teorik altyapının yazılmaya başlanması.

- **4. Hafta (5 Ekim - 11 Ekim): Girdi Ayrıştırıcı (InputParser) ve Temel FIFO İskeleti**
  - Girdi dosyasından referans dizisini ayrıştıran modülün (`InputParser`) kodlanması.
  - Varsayılan çerçeve boyutu (Frame Size = 3) üzerinden FIFO mantığını işleten ilk çalışan prototipin (PoC) kurulması.
  - Diğer algoritmaların (LRU, Clock, Optimal) modül şablonlarının açılması.

- **5. Hafta (12 Ekim - 18 Ekim): FIFO Doğrulaması (Belady Testi) ve Modül Geliştirmeleri**
  - FIFO PoC'sinin literatürdeki bilinen Belady dizisi (`1, 2, 3, 4, 1, 2, 5, 1, 2, 3, 4, 5`) ile test edilerek 3 frame'de 9 fault verdiğinin manuel/birim testle doğrulanması.
  - LRU, Clock ve Optimal modüllerinin çekirdek kodlama çalışmalarının devam ettirilmesi.
  - Sprint 1 ara kontrolü için kod deposu ve dokümantasyonun derlenmesi.

- **6. Hafta (19 Ekim - 25 Ekim): Entegrasyon Başlangıcı**
  - LRU ve Clock algoritmalarının `PageReplacer` çekirdeğine bağlanması ve ilk ortak çalışma denemeleri.
  - Modüller arası veri aktarım uyumunun kontrol edilmesi.

- **7. Hafta (26 Ekim - 1 Kasım): Optimal Entegrasyonu, Dinamik Parametreler ve İzleme (Trace)**
  - Optimal algoritmasının entegrasyonunun tamamlanması ve 4 algoritmanın ortak girdiyle koşturulması.
  - Sabit çerçeve boyutunun komut satırından dinamik olarak (veya dosya başlığından) alınabilir hale getirilmesi.
  - Bellekteki sayfa değişimlerinin, kurban sayfaların ve Hit/Fault anlarının adım adım ekranda gösterildiği izleme (trace) çıktısının oluşturulması.

- **8. Hafta (2 Kasım - 8 Kasım): Deney 2 (1'den 7'ye Frame Testleri) ve Karşılaştırmalı Analiz**
  - 1'den 7'ye kadar değişen çerçeve boyutlarında (README Deney 2 standartları) 4 algoritmanın başa baş koşturulması.
  - Hit/Fault oranlarının, Clock algoritmasının LRU'ya yakınsama başarımının ve FIFO'da Belady anomalisinin karşılaştırma matrisine dökülmesi.
  - 3. haftada açılan teknik rapor iskeletine test sonuçlarının, tabloların ve mimari açıklamaların işlenmesi.

- **9. Hafta (9 Kasım - 15 Kasım): Tampon Hafta: Refactoring, Hata Ayıklama ve Canlı Demo Hazırlığı**
  - Olası gecikmeler ve edge-case'ler için tampon süreç: Kod temizleme, yorum satırlarının eklenmesi ve bellek yönetimi kontrolleri.
  - Hoca karşısında terminalden gösterilecek canlı demo senaryolarının ve test girdi dosyalarının hazırlanması.
  - Nihai teknik raporun gözden geçirilip teslim formatına getirilmesi.

- **10. Hafta (16 Kasım - 22 Kasım): Final Proje Teslimi ve Canlı Kod Demosu**
  - Git deposunun nihai sürümünün (tüm kaynak kodlar, test dosyaları ve teknik rapor) teslim edilmesi.
  - Simülatörün hoca karşısında canlı olarak derlenip farklı parametrelerle çalıştırılması (canlı terminal demosu).
  - Algoritma tasarımları, karşılaştırma metrikleri ve elde edilen sonuçlara dair soruların yanıtlanması.



---

## 👥 Ekip ve Görev Dağılımı

| Ekip Üyesi | Zimmetlenen Algoritma | Sistem Sorumluluğu & Modül |
|---|---|---|
| **Sudenur** ([@sdnrkaleli](https://github.com/sdnrkaleli)) | **Clock (İkinci Şans)** | Mimari dokümantasyon, derleme altyapısı (`Makefile`), Git koordinasyonu ve otomatik testler (Belady doğrulaması) |
| **Melikenur** ([@melikenur13](https://github.com/melikenur13)) | **LRU** | Veri yapıları (`Frame`, `Page`) ve Deney 2 analizi / grafikler |
| **Kubilay** ([@PnterNN](https://github.com/PnterNN)) | **Optimal (OPT)** | Girdi işleme ve ayrıştırıcı modülü (`InputParser`) ve adım adım izleme (trace) çıktısı |
| **Ahmet Efe** ([@AhmetEfe0](https://github.com/AhmetEfe0)) | **FIFO** | Simülasyon çekirdek motoru (`SimulationEngine` / `PageReplacer` arayüzü) ve PoC |

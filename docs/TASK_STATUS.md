# Gerçekleşen işler ve görev kayıtları — 10 Kasım 2026

Bu kayıt GitHub ana dalı, açık PR'lar ve doğrulanan yerel testlere dayanır.
GitHub görevlerinin sahipleri ve açık/kapalı durumları bu belgeyle değiştirilmez.
Bir görevin kodunun yazılması, PR açılması ve main'e alınması ayrı aşamalardır.

## Ana dalda tamamlananlar

| İş | Katkı / kayıt | Doğrulama |
|---|---|---|
| InputParser | Kubilay; PR #1 birleşti, görev #4 kapalı | Ayraçlar, boş/geçersiz/negatif/taşan girdi kontrolleri. |
| FIFO prototipi | Ahmet Efe; PR #6 birleşti, görev #5 kapalı | 3 çerçevede Belady dizisi 9, ikinci örnek 15 fault. |
| Derleme ve Windows çıktı filtresi | Sudenur; PR #12 birleşti | GNU Make ile clean/build; header değişiminde yeniden derleme; exe filtreleme. |
| Ortak header ve yönetici | Melikenur'un iskelet geçmişi (#11), entegrasyon PR #13 ile birleşti | Tek Frame ve Simulator düzeni; ortak arayüz testleri geçti. |
| Modüler FIFO ve çerçeve seçimi | Ahmet'in karar mantığı PR #13 ile taşındı | Dinamik çerçeve, hit/fault özeti, make test; 3/4 çerçeve doğrulandı. |

Ana dalın doğrulanan commit'i: `b008ce3d45d751682d8a80e13033661dfeaa1ee8`.

## Henüz main'e alınmayanlar

| İş | Sorumlu / kayıt | Durum ve kalan bağlantı |
|---|---|---|
| Optimal | Kubilay; görev #8 ve PR #10 açık | Algoritma ve kendi testleri mevcut; testler geçti. Komut satırı seçimi ve ortak çıktı bağlantısı eksik. |
| Clock | Sudenur; görev #9 açık | Uzak dalda bağımsız prototip mevcut. Ortak arayüz, yönetici bağlantısı ve kabul testleri tamamlanmış sayılmaz. |
| LRU | Melikenur; görev #7 açık | İncelenen uzak dallarda uygulama görülmedi. Yerelde paylaşılmamış çalışma olmadığı sonucu çıkarılamaz. |

PR #13 doğrulanan commit'i: `19293042c0d3387c1b3e27e32ff64b168157b796`.
Bu belgedeki durum tarihli bir kayıttır; yeni merge sonrasında güncellenmelidir.

## Kayıt tutarlılığı

- Görev #2 kapalı, fakat kontrol kutuları boş. Derleme ve çıktı filtresi main'de doğrulandı; belge düzeltmeleri PR #14 ile birleşti. Kutular sadece ilgili teslim gerçekten tamamlandığında güncellenmeli.
- PR #11, commit geçmişini içeren PR #13 birleşince GitHub tarafından birleşmiş olarak işaretlendi. Görev #3'ün güncel açık/kapalı durumu ayrıca izlenmelidir; bu belge issue durumunu değiştirmez.
- Görev #8'de algoritma kutuları işaretli; Optimal'ın ana programa bağlandığı anlamına gelmez.
- Görev #9'da dal/prototip var. Görülen kod ve açık kutuların farkı sahibiyle kontrol edilmeli; otomatik olarak “tamamlandı” işaretlenmemeli.
- Görev #4 ve #5'in kapalı olması artık birleşen parser/FIFO prototipleriyle uyumlu. Sonraki genişletmeler ayrı teslimlerdir.

## Doğrulananlar ve sınırlar

- Ana dal temiz klasörde gerçek GNU Make ile derlendi; kaynaklar GitHub blob kimlikleriyle doğrulandı.
- Parser için ayraç/sınır durumları ve hatalı girdiler test edildi.
- PR #13'te FIFO'nun 3 çerçeveli davranışı önceki sürümle 50 dizide adım adım karşılaştırıldı; eşleşti.
- PR #13'te Belady dizisi 4 çerçevede 10 fault / 2 hit verdi.
- Mevcut Optimal testleri hem kendi header'ıyla hem güncel ortak header ile geçti; bu, ana program entegrasyon testi değildir.
- GitHub'da otomatik CI testi görülmedi. Yerel testlerin geçtiği, GitHub CI varmış gibi sunulmaz.

## Sonraki teslimler

Diğer algoritmaların ortak yapıya bağlantısı, dört algoritmanın adil karşılaştırması,
1–7 çerçeve deneyleri, rapor, akış şemaları ve demo hazırlığı devam eder.
Kişi bazlı yeni teslim koşulları sonraki görev paylaşımı adımında netleştirilecektir.
Bu kayıttan kesin bir tamamlanma yüzdesi çıkarılmaz; yaklaşık %80 hedefi için somut demo ölçütleri kullanılmalıdır.

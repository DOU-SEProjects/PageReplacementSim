# Sudenur — sunum notu

## Kısa anlatım

Projede Clock, yani İkinci Şans sayfa değiştirme algoritmasını ortak simülatör yapısına bağladım.

Clock, bellekteki sayfaların referans bitlerini ve dairesel ilerleyen bir ibreyi kullanıyor. Bir sayfa istendiğinde önce bellekte olup olmadığı kontrol ediliyor. Sayfa varsa hit sayısı artırılıyor ve referans biti `1` yapılıyor.

Sayfa bellekte yoksa fault sayısı artırılıyor. İbre, gösterdiği çerçevenin referans bitine bakıyor. Bit `1` ise onu `0` yapıp ilerliyor; böylece sayfaya ikinci bir şans veriliyor. İlk `0` bitli çerçeve bulunduğunda yeni sayfa oraya yerleştiriliyor. Yeni sayfanın biti `1` yapılıyor ve ibre sonraki çerçeveye ilerliyor.

Bağımsız prototipi `PageReplacer` arayüzüne uyarladım. Böylece Clock, diğer algoritmalarla aynı bellek yapısını ve sayaçları kullanıyor. Adım çıktısını ortak `Simulator` üretiyor. Programda `clock` seçeneğiyle çalışıyor.

Testlerde ilk 10 referanslık örnekte 7 fault ve 3 hit elde ettim. Belady dizisinde 3 çerçevede 9 fault ve 3 hit, 4 çerçevede 10 fault ve 2 hit doğrulandı. Tek çerçeve, ikinci şans, ibrenin başa dönmesi ve geçersiz girdiler kontrol edildi. Ayrıca 21.844 küçük dizi/çerçeve kombinasyonunda sonuçları bağımsız bir ikinci şans kuyruğuyla karşılaştırdım.

Clock, yakın zamanda kullanılan sayfalara ikinci şans vererek bellekte hangi sayfanın değiştirileceğine karar verir.

## Kod açıldığında anlatılacak yerler

| Kod | Neden yazdım? |
|---|---|
| [Clock sınıfı ve ibre](https://github.com/DOU-SEProjects/PageReplacementSim/blob/7d668541a2f6a8355f34a95a1200fb076d427711/include/clock.h#L5-L9) | Ortak arayüzü kullanmak ve ibrenin konumunu erişimler arasında korumak için. |
| [Hit kontrolü](https://github.com/DOU-SEProjects/PageReplacementSim/blob/7d668541a2f6a8355f34a95a1200fb076d427711/src/clock.cpp#L5-L12) | Sayfa bellekteyse yeniden yüklememek, hit sayısını ve referans bitini güncellemek için. |
| [İkinci şans taraması](https://github.com/DOU-SEProjects/PageReplacementSim/blob/7d668541a2f6a8355f34a95a1200fb076d427711/src/clock.cpp#L13-L17) | Referans biti `1` olan sayfalara ikinci şans verip değiştirilecek çerçeveyi bulmak için. |
| [Sayfayı yerleştirme ve ibreyi ilerletme](https://github.com/DOU-SEProjects/PageReplacementSim/blob/7d668541a2f6a8355f34a95a1200fb076d427711/src/clock.cpp#L18-L20) | Yeni sayfayı yüklemek, bitini `1` yapmak ve sonraki taramanın başlangıcını belirlemek için. |
| [`clock` seçimi](https://github.com/DOU-SEProjects/PageReplacementSim/blob/7d668541a2f6a8355f34a95a1200fb076d427711/src/main.cpp#L31-L33) | Clock’u ortak programdan çalıştırmak için. |
| [Clock testleri](https://github.com/DOU-SEProjects/PageReplacementSim/blob/7d668541a2f6a8355f34a95a1200fb076d427711/tests/clock_test.cpp#L58-L90) | Beklenen sonuçları, referans bitlerini, sınır durumlarını ve ortak çıktıyı doğrulamak için. |

## Gelebilecek sorular

**Clock ile FIFO’nun farkı nedir?**  
FIFO, ilk yüklenen sayfayı çıkarır. Clock ise referans biti `1` olan sayfaya ikinci şans verir; bu yüzden her zaman FIFO ile aynı sayfayı çıkarmaz.

**Bütün referans bitleri her seferinde sıfırlanıyor mu?**  
Hayır. İbre yalnızca geçtiği `1` bitlerini sıfırlar. İlk `0` bitli çerçevede durur. Bütün bitler `1` ise tam tur atarak hepsini sıfırlayabilir.

**Yeni sayfa yerleştirildiğinde biti kaç olur?**  
`1` olur. Sayfa o anda istendiği ve kullanıldığı için referans verilmiş kabul edilir.

**Hit olduğunda ibre ilerliyor mu?**  
Bu uygulamada ilerlemiyor. Yalnızca ilgili sayfanın biti `1` yapılıyor; ibre yer açma işleminde ilerliyor.

**İbre dizinin sonuna gelince ne oluyor?**  
Çerçeve sayısına göre mod işlemi kullanıldığı için yeniden sıfırıncı indekse dönüyor.

**Ekrandaki FAULT program hatası mı?**  
Hayır. İstenen sayfanın bellekte bulunmadığını ve yüklenmesi gerektiğini gösteriyor.

**Adım çıktısını Clock mu yazdırıyor?**  
Hayır. Clock belleği ve sayaçları güncelliyor. Ortak çıktıyı `Simulator` üretiyor; böylece aynı adım iki kez yazdırılmıyor.

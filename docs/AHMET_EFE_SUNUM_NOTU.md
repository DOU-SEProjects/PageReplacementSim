# Ahmet Efe — sunum notu

## Kısa anlatım

Projede FIFO algoritmasını ortak `PageReplacer` arayüzüne bağladım ve FIFO, OPT, Clock algoritmalarını aynı girdiyle karşılaştıran `compare` komutunu ekledim. OPT ve Clock algoritmalarının kendisini ekip arkadaşlarım geliştirdi; ben bunları yeniden yazmadan mevcut ortak simülatör üzerinden çalıştırdım.

FIFO bir sayfaya isabet ederse hit sayacını artırır ve tahliye sırasını değiştirmez. Bellek dolu değilse yeni sayfayı ilk boş çerçeveye yerleştirir. Bellek doluysa dairesel `next_victim` indisiyle en önce yüklenen sayfayı çıkarır. Bu yüzden FIFO bazı dizilerde, çerçeve sayısı arttığında bile daha fazla sayfa hatası üretebilir.

Karşılaştırma komutunda her algoritma için yeni bir nesne oluşturuyorum. Böylece FIFO, OPT ve Clock aynı referans dizisini ve çerçeve sayısını kullanıyor, her biri boş bellekle başlıyor. Sonuç tablosu referans sayısını, çerçeve sayısını, hit ve fault sayılarını ve oranlarını gösteriyor. Bu çalışma sürümünde LRU henüz bulunmuyor; ekipteki LRU uygulaması hazır olduğunda karşılaştırmaya eklenebilir.

Belady dizisinde 3 çerçeveyle FIFO 9 fault / 3 hit, OPT 7 fault / 5 hit, Clock 9 fault / 3 hit üretti. 4 çerçevede FIFO 10 fault, OPT 6 fault, Clock 10 fault verdi. FIFO'nun 3 çerçevedeki 9 hatadan 4 çerçevedeki 10 hataya çıkması Belady anomalisini gösteriyor.

## Kod açıldığında anlatılacak yerler

| Kod | Neden yazdım? |
|---|---|
| [FIFO hit ve kurban seçimi](../src/fifo.cpp#L3-L25) | Hit sayacını güncellemek, boş çerçeveyi kullanmak ve bellek dolunca sıradaki FIFO kurbanını değiştirmek için. |
| [Algoritma nesnesi oluşturma](../src/main.cpp#L15-L22) | Seçilen mevcut algoritmayı ortak `PageReplacer` türü üzerinden çalıştırmak için. OPT ve Clock sınıfları ekip arkadaşlarımın uygulamalarıdır. |
| [`compare` modu ve sonuç tablosu](../src/main.cpp#L42-L64) | Her algoritmayı aynı girdi ve çerçeve sayısıyla yeni nesnede çalıştırıp hit/fault sayılarını ve oranlarını yan yana göstermek için. |
| [Ortak simülasyon döngüsü](../src/simulator.cpp#L10-L29) | Sayfa erişimlerini algoritmaya iletmek ve tekli çalıştırmada adım izini ortak biçimde üretmek için. |
| [Karşılaştırma testi](../tests/comparison_test.cpp#L14-L33) | Her algoritmada `hit + fault = referans sayısı` koşulunu ve Belady dizisinin beklenen sonuçlarını doğrulamak için. |
| [`make test` bağlantısı](../Makefile#L25-L26) | Karşılaştırma testini proje test akışına dahil etmek için. |

## Gelebilecek sorular

**Neden her algoritma için yeni nesne oluşturuluyor?** Her çalışma boş çerçevelerden başlamalı. Aynı nesne tekrar kullanılsa önceki çalışmanın belleği ve sayaçları sonraki sonucu etkileyebilirdi.

**OPT'yi veya Clock'u sen mi yazdın?** Hayır. Algoritma kodları ekip arkadaşlarımın çalışmaları. Karşılaştırma modunda bu sınıfları ortak `PageReplacer` arayüzü üzerinden kullandım.

**OPT neden daha az fault verdi?** OPT, tüm referans dizisini bildiği için bellekteki sayfalardan gelecekte en geç kullanılacak olanı çıkarır. Bu nedenle diğer algoritmalar için teorik karşılaştırma alt sınırı sağlar; gerçek işletim sistemi bu geleceği önceden bilemez.

**FIFO ile Clock neden aynı sonucu verdi?** Bu özel girdi ve çerçeve sayısında toplam fault/hit sayıları eşit çıktı. Clock yine de referans bitlerini ve ikinci şans kuralını kullanır; sayfa tahliye sırası FIFO ile aynı olmak zorunda değildir.

**LRU neden tabloda yok?** Bu çalışma sırasında ortak arayüze bağlı LRU kodu bulunmuyordu. LRU ekip arkadaşım tarafından eklendiğinde algoritma seçicisine ve karşılaştırma listesine eklenebilir.

**Karşılaştırma adım izlerini de gösteriyor mu?** Karşılaştırma modu okunabilir bir özet tablosu üretir. Algoritmaları ayrı ayrı çalıştırınca mevcut `Simulator` adım adım çerçeve izini göstermeye devam eder.

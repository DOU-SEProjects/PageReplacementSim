# Kubilay — sunum notu

## Kısa anlatım

Merhaba, ben Kubilay. Projede girdi işleme modülünü ve Optimal sayfa değiştirme algoritmasını geliştirdim.

Önce `InputParser` modülünü yazdım. Bu modül metin dosyasındaki sayfa numaralarını okuyor. Boşluk ve virgülle ayrılmış girdileri işliyor. Negatif sayı, geçersiz karakter, sayı taşması, boş dosya ve bulunamayan dosya gibi durumlarda hata veriyor. Böylece algoritmalar aynı, doğrulanmış referans dizisini kullanabiliyor.

Ardından Optimal algoritmasını geliştirdim. Bellekte boş çerçeve varsa yeni sayfayı oraya yerleştiriyor. Bellek doluysa mevcut sayfaların gelecekteki ilk kullanım yerlerine bakıyor. En geç kullanılacak sayfayı, bir daha kullanılmayacak sayfa varsa onu, çıkarıyor. Algoritmayı ortak `PageReplacer` arayüzüne ve `Simulator` yapısına bağladım. Programda `opt` seçeneğiyle çalışıyor.

Testlerde Belady dizisi için 3 çerçevede 7 fault ve 5 hit, 4 çerçevede 6 fault ve 6 hit elde ettim. Tek çerçeve, boş dizi, geçersiz kapasite ve yanlış erişim sırası durumlarını da kontrol ettim. Ayrıca Clock entegrasyonunu inceleyip test ederek PR #24'ün ana dala alınmasına katkıda bulundum.

Optimal, gelecekteki erişimleri önceden bildiği için gerçek sistemlerde doğrudan uygulanamaz. Projede diğer algoritmaların fault sayılarını karşılaştırmak için bir ölçüt sağlar.

## Kod açıldığında anlatılacak yerler

| Kod | Neden yazdım? |
|---|---|
| [Virgülleri boşluğa çevirme](https://github.com/DOU-SEProjects/PageReplacementSim/blob/a431ec2/src/input_parser.cpp#L18-L32) | `1,2,3` ve `1 2 3` girdilerinin aynı biçimde ayrıştırılması için. |
| [Sayı doğrulama](https://github.com/DOU-SEProjects/PageReplacementSim/blob/a431ec2/src/input_parser.cpp#L35-L76) | Negatif, harf içeren, taşan veya boş girdinin simülasyona girmesini önlemek için. |
| [Dosyayı okuma](https://github.com/DOU-SEProjects/PageReplacementSim/blob/a431ec2/src/input_parser.cpp#L79-L123) | Dosyayı açıp içeriğini ayrıştırıcıya aktarmak ve dosya hatalarını açıkça bildirmek için. |
| [Optimal kurban seçimi](https://github.com/DOU-SEProjects/PageReplacementSim/blob/a431ec2/src/optimal.cpp#L14-L38) | Bellekteki sayfalardan gelecekte en geç kullanılacak olanı seçmek için. |
| [Hit, fault ve boş çerçeve işlemi](https://github.com/DOU-SEProjects/PageReplacementSim/blob/a431ec2/src/optimal.cpp#L41-L72) | İsabeti saymak, boş yer varsa kullanmak ve yalnızca bellek doluyken sayfa çıkarmak için. |
| [`opt` seçimi](https://github.com/DOU-SEProjects/PageReplacementSim/blob/a431ec2/src/main.cpp#L22-L30) | Optimal'i ortak simülatörde komut satırından çalıştırmak için. |
| [Optimal testleri](https://github.com/DOU-SEProjects/PageReplacementSim/blob/a431ec2/tests/optimal_test.cpp#L14-L64) | Fault/hit sonuçlarını, sınır durumlarını ve ortak çıktıyı doğrulamak için. |

## Gelebilecek sorular

**Neden girdi kontrolü algoritmanın içinde değil?** Her algoritmanın aynı doğrulanmış veriyi kullanması ve kontrol kodunun tekrarlanmaması için.

**Neden önce boş çerçeve aranıyor?** Boş yer varken bellekteki bir sayfayı çıkarmaya gerek yok. Kurban seçimi yalnızca bellek dolduğunda yapılıyor.

**Optimal geleceği nasıl biliyor?** Simülasyon başlamadan önce referans dizisinin tamamı okunuyor. Algoritma mevcut adımdan sonraki erişimleri tarıyor.

**Adım adım çıktıyı sen mi yazdın?** Ortak çıktıyı `Simulator` üretiyor. Ben Optimal'i bu yapıya bağladım ve çıktıdaki adım sayısını test ettim.

# Sayfa Değiştirme Algoritmalarının Karşılaştırılması

## 1. Amaç

Bu çalışmanın amacı, işletim sistemlerinde kullanılan FIFO, LRU, Optimal ve Clock sayfa değiştirme algoritmalarının farklı çerçeve sayılarındaki performanslarını karşılaştırmaktır.

## 2. Test Ortamı

- Programlama dili: C++17
- Geliştirme ortamı: Visual Studio Code
- İşletim sistemi: macOS
- Girdi dosyası: data/input.txt
- Toplam sayfa isteği: 12
- Test edilen çerçeve sayıları: 1–7

Kullanılan sayfa referans dizisi:

1, 2, 3, 4, 1, 2, 5, 1, 2, 3, 4, 5

## 3. Algoritmalar

### FIFO (First In First Out)
Belleğe ilk giren sayfa, değiştirme gerektiğinde ilk çıkarılır.

### LRU (Least Recently Used)
En uzun süredir kullanılmayan sayfa bellekten çıkarılır.

### Optimal
Gelecekte en uzun süre kullanılmayacak sayfa değiştirilir. Teorik olarak en düşük sayfa hatası sayısını sağlar.

### Clock
Sayfaların referans bitlerini kullanarak ikinci şans yaklaşımıyla değiştirme yapar.

## 4. Test Sonuçları

Aşağıdaki tabloda algoritmaların farklı çerçeve sayılarındaki toplam sayfa hataları gösterilmektedir.

| Çerçeve Sayısı | FIFO | LRU | Optimal | Clock |
|---|---|---|---|---|
| 1 | 12 | 12 | 12 | 12 |
| 2 | 12 | 12 | 9 | 12 |
| 3 | 9 | 10 | 7 | 9 |
| 4 | 10 | 8 | 6 | 10 |
| 5 | 5 | 5 | 5 | 5 |
| 6 | 5 | 5 | 5 | 5 |
| 7 | 5 | 5 | 5 | 5 |

## 5. Sonuçların Analizi

- Optimal algoritması, özellikle 2–4 çerçeve aralığında en az sayfa hatasını üretmiştir.
- FIFO ve Clock algoritmaları bu test dizisinde aynı sonuçları vermiştir.
- LRU algoritması 3 çerçevede FIFO'dan daha fazla, 4 çerçevede ise daha az sayfa hatası üretmiştir.
- FIFO algoritmasında çerçeve sayısı 3'ten 4'e çıkarıldığında sayfa hatası 9'dan 10'a yükselmiştir. Bu durum Belady anomalisi olarak bilinir.
- Çerçeve sayısı 5 veya daha fazla olduğunda bütün algoritmalar 5 sayfa hatası üretmiştir.

## 6. Genel Değerlendirme

Test sonuçlarına göre Optimal algoritması en iyi performansı göstermiştir. Ancak gelecekteki sayfa isteklerinin bilinmesini gerektirdiğinden gerçek sistemlerde doğrudan uygulanması zordur.

LRU, geçmiş kullanım bilgilerini dikkate alırken FIFO daha basit bir değiştirme politikası kullanır. Clock algoritması ise referans bitleriyle ikinci şans mekanizması uygular.

Sonuç olarak algoritmaların performansı, çerçeve sayısına ve sayfa referans dizisine bağlı olarak değişmektedir.
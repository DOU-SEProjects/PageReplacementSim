# WPF Görselleştirici — sunum notu

`gui/` klasöründeki uygulama, C++ simülatörünün dört algoritmasını adım adım görselleştirir ve aynı girdiyle C++ programının çıktısını karşılaştırarak doğrular.

## Çalıştırma

Geliştirme bilgisayarında (.NET SDK kurulu):

```powershell
dotnet run --project gui/PageReplacementSim.Gui
```

Ders bilgisayarında .NET kurulu değilse, önceden kendi içinde çalışan bir klasör üretin ve klasörün tamamını USB'ye kopyalayın (~150 MB):

```powershell
dotnet publish gui/PageReplacementSim.Gui -c Release -r win-x64 --self-contained -o gui/publish
```

Sonra `gui/publish/PageReplacementSim.Gui.exe` dosyasını çalıştırın. **Tek dosya (`PublishSingleFile`) kullanmayın**; WPF'in yerel bileşeni o modda açılmıyor.

Testler (C# çekirdeği ↔ docs tablosu ↔ C++ `simulator.exe`):

```powershell
dotnet run --project gui/PageReplacementSim.Tests
```

`make` ile derlenmiş `simulator.exe` depo kökünde ya da `build/` altında varsa, testler ve "Proje ve Doğrulama" sekmesi onu otomatik bulur.

Slaytlara koymak için tüm ekranların PNG görüntüsü:

```powershell
dotnet run --project gui/PageReplacementSim.Gui -- --screenshots ekran-goruntuleri
```

## Ekranlar

| Sekme | Ne gösterir? |
|---|---|
| ▶ Adım Adım | Seçilen algoritmanın zaman çizelgesi (sütun = adım, satır = çerçeve). Sağda her adımın Türkçe açıklaması ve algoritmanın iç durumu: FIFO kuyruğu, LRU zamanları, OPT'nin gelecek mesafeleri, Clock kadranı ve referans bitleri. |
| ⚖ Karşılaştırma | Aynı girdi ve çerçeve sayısıyla dört algoritmanın fault/hit sayıları, yığılmış çubuklar ve dört zaman çizelgesi. |
| 📈 Çerçeve Analizi · Belady | 1–N çerçeve için fault grafiği ve tablosu. Belady anomalisini otomatik bulup işaretler. |
| 🧩 Proje ve Doğrulama | Mimari diyagramı, ekip görev dağılımı ve **C++ ile doğrula** düğmesi. |

Sol paneldeki referans dizisi ve çerçeve sayısı bütün sekmeler için ortaktır. Değiştirince her şey anında yeniden hesaplanır.

## Kısayollar

| Tuş | İşlev |
|---|---|
| Boşluk | Oynat / durdur |
| ← → | Bir adım geri / ileri |
| Home / End | Başa / sona |
| 1 2 3 4 | FIFO · LRU · OPT · Clock |
| F11 (Esc ile çıkış) | Tam ekran sunum modu (yazılar %115) |
| Ctrl + / Ctrl − / Ctrl 0 | Yakınlaştır / uzaklaştır / sıfırla |

Dizi kutusuna yazarken kısayollar kapalıdır. Kutunun dışına tıklayın ya da Esc'ye basın.

## Önerilen 5 dakikalık demo akışı

1. **Açılış (30 sn).** F11 ile sunum moduna geçin. Belady dizisi (`1 2 3 4 1 2 5 1 2 3 4 5`) ve 3 çerçeve yüklü gelir. "Dört algoritma aynı diziyi işleyecek" deyin.
2. **FIFO (1 dk).** `1`'e basın, `→` ile 4. adıma kadar ilerleyin: ilk üç sayfa boş çerçevelere yerleşir, 4. adımda bellek dolar ve kuyruğun başındaki sayfa çıkar. Sağdaki "Algoritmanın İçi" panelinde kırmızı kutu, sıradaki kurbanı gösterir.
3. **LRU ve OPT (1 dk).** Aynı adımdayken `2` ve `3`'e basın; tablo aynı adımda kalır, yalnızca karar değişir. OPT'de "Gelecek" şeridini gösterin: "Optimal geleceği bildiği için en geç lazım olacak sayfayı atıyor; gerçek sistemde bunu bilemeyiz, bu yüzden alt sınır."
4. **Clock (1 dk).** Sol panelden **Ders kitabı (20)** örneğini yükleyin, `4`'e basın ve 4. adıma gidin. Üç sayfanın da biti 1 olduğu için ibre tam tur atıp hepsine ikinci şans verir, sonra ilk çerçeveyi çıkarır. Bu, Clock'un en anlaşılır anı.
5. **Karşılaştırma ve Belady (1 dk).** Belady dizisine dönün. **Karşılaştırma** sekmesinde OPT 7, FIFO/Clock 9, LRU 10 fault. **Çerçeve Analizi** sekmesinde FIFO ve Clock'un 3 → 4 çerçevede 9 → 10'a çıktığı kırmızı işaretli. "Bellek büyüdü ama hata arttı; LRU ve OPT yığın algoritması olduğu için bunu yapmaz."
6. **Doğrulama (30 sn).** **Proje ve Doğrulama** sekmesinde **C++ ile doğrula**'ya basın. Dört algoritma için "12 adımın hepsi birebir aynı" çıkar. Görselleştiricinin ekibin C++ koduyla aynı sonucu verdiğinin canlı kanıtı.

## Gelebilecek sorular

**Arayüz C++ kodunu mu çalıştırıyor?** Görselleştirme, C++ sınıflarının birebir C# karşılıklarını kullanıyor; ara durumları (ref biti, ibre, gelecek mesafesi) göstermek için bu gerekliydi. Doğruluğu iki yoldan kanıtlanıyor: test projesi docs tablosundaki 28 değeri ve 224 C++ çalıştırmasını adım adım karşılaştırıyor; uygulamadaki **C++ ile doğrula** düğmesi de aynı karşılaştırmayı canlı yapıyor.

**Neden FIFO ve Clock bu dizide aynı sonucu veriyor?** Clock, FIFO sırasına referans biti eklenmiş hâlidir; yeniden kullanılmayan sayfalar için ikisi aynı kararı verir. Belady dizisinde ikinci şans toplam sonucu değiştirmiyor. Ders kitabı dizisinde 3 çerçevede fark görülür: FIFO 15, Clock 14 fault (Karşılaştırma sekmesinde gösterilebilir).

**OPT neden gerçek sistemde yok?** Gelecekteki erişimleri bilmeyi gerektirir. Projede diğer algoritmaların ne kadar iyi olduğunu ölçmek için alt sınırdır.

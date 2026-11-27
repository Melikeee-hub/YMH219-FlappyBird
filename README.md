# 🐦 YMH219-FlappyBird

Windows Forms üzerinde C# ile geliştirilmiş, **Flappy Bird benzeri** bir masaüstü oyunu.
Nesne Tabanlı Programlama (YMH 219) dersi uygulama ödevi olarak hazırlanmıştır.

---

## 📸 Ekran Görüntüleri

| Oyun Ekranı | Game Over Ekranı |
|:---:|:---:|
| ![Oyun ekranı](gorsel1.png) | ![Game Over ekranı](gorsel2.png) |

---

## ✨ Özellikler

- 🪂 Kuş **yer çekimi** etkisiyle aşağı düşer, klavye ile yukarı zıplar.
- 🟩 **3 engel** sağdan sola hareket eder. Ekran dışına çıkan engel, rastgele yeni bir boşlukla yeniden konumlandırılır.
- 💥 Kuş borulara, zemine veya tavana çarptığında oyun durur ve **GAME OVER** gösterilir.
- 🏆 Engeller başarıyla geçildikçe **skor** artar.
- ⚡ Her **5 skorda** oyun hızı artar.
- 🔄 **Yeni Oyun** butonu veya **R** tuşu ile oyun yeniden başlatılır.

---

## 🎮 Nasıl Oynanır

| Tuş / Kontrol | İşlev |
|:---:|---|
| `SPACE` veya `↑` | Kuşu zıplatır, ilk basışta oyunu başlatır |
| `R` | Oyunu yeniden başlatır |
| **Yeni Oyun** butonu | Oyunu yeniden başlatır |

**Amaç:** Borulara çarpmadan mümkün olduğunca çok engel geçerek yüksek skor yapmak.

---

## ⚙️ Oyun Nasıl Çalışır

1. **Oyun döngüsü:** `Timer` her 20 ms'de bir çalışır (yaklaşık saniyede 50 kare).
2. **Kuşun hareketi:** Her turda hız yer çekimi kadar artar, konum hıza göre değişir. SPACE'e basılınca hız yukarı yönlü yapılır.
3. **Boruların hareketi:** Her boru turda hız kadar sola kayar. Soldan çıkan boru, en sağdaki borunun arkasına rastgele yeni bir boşlukla taşınır.
4. **Çarpışma:** Kuşun dikdörtgeni ile üst ve alt boru dikdörtgenleri `IntersectsWith` ile karşılaştırılır. Zemin ve tavan için konum kontrol edilir.
5. **Skor:** Bir boru kuşun soluna geçtiğinde skor bir kez artar. Her 5 skorda hız yükselir.
6. **Çizim:** Tüm nesneler `OnPaint` içinde çizilir, `DoubleBuffered` ile titreme engellenir.

---

## 🧱 Sınıf Yapısı

| Sınıf | Görevi |
|---|---|
| `Bird` | Kuşun konumu, hızı, zıplaması ve çizimi |
| `Pipe` | Üst ve alt boru dikdörtgenleri, hareket ve çizim |
| `Form1` | Oyun döngüsü (Timer), klavye olayları, skor ve oyun durumu yönetimi |

**Kullanılan ders kavramları:** sınıf ve nesne kullanımı, özellikler (properties), `Timer` ile oyun döngüsü, klavye olayları (`KeyDown`), koşullar ve sayaçlar, `List<T>` koleksiyonu, dikdörtgen çarpışma kontrolü.

---

## 🛠️ Kullanılan Teknolojiler

- C# / .NET 10
- Windows Forms
- Visual Studio 2022
- Git ve GitHub
- Harici NuGet paketi kullanılmamıştır.

---

## ▶️ Kurulum ve Çalıştırma

1. Depoyu klonlayın veya **Code → Download ZIP** ile indirin.
2. ZIP indirdiyseniz klasöre çıkarın.
3. `YMH219-FlappyBird.slnx` dosyasını Visual Studio ile açın.
4. **F5** tuşuna basarak çalıştırın.

> **Gereksinim:** Windows ve ".NET masaüstü geliştirme" iş yükü yüklü Visual Studio.

---

## ⚠️ Bilinen Sınırlamalar ve Geliştirme Notları

- En yüksek skor dosyada saklanmamaktadır.
- Ses efekti bulunmamaktadır.
- Zorluk seviyesi yalnızca hız artışıyla sınırlıdır.

**Gelecek geliştirmeler:**

- [ ] En yüksek skoru dosyada saklama
- [ ] Ses efektleri
- [ ] Farklı zorluk seviyeleri

---

## 👤 Öğrenci Bilgileri

| | |
|---|---|
| **Ad Soyad** Melike Keke
| **Öğrenci No** 250541003
| **Ders**  Nesne Tabanlı Programlama (YMH 219) 

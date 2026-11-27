🐦 YMH219-FlappyBird

Windows Forms üzerinde C# ile geliştirilmiş, Flappy Bird benzeri bir masaüstü oyunu. Nesne Tabanlı Programlama (YMH 219) dersi uygulama ödevi olarak hazırlanmıştır.

📸 Ekran Görüntüleri
Oyun Ekranı	Game Over Ekranı
<img src="gorsel1.png" width="320" alt="Oyun ekranı">	<img src="gorsel2.png" width="320" alt="Game Over ekranı">
✨ Özellikler
Kuş yer çekimi etkisiyle aşağı düşer, klavye ile yukarı zıplar.
3 engel sağdan sola hareket eder; ekran dışına çıkan engel, rastgele yeni bir boşlukla yeniden konumlandırılır.
Kuş borulara, zemine veya tavana çarptığında oyun durur ve GAME OVER gösterilir.
Engeller başarıyla geçildikçe skor artar.
Her 5 skorda oyun hızı artar.
Yeni Oyun butonu veya R tuşu ile oyun yeniden başlatılır.
🎮 Kontroller
Tuş	İşlev
SPACE veya ↑	Kuşu zıplatır, ilk basışta oyunu başlatır
R	Oyunu yeniden başlatır
Yeni Oyun butonu	Oyunu yeniden başlatır
🧱 Sınıf Yapısı
Sınıf	Görevi
Bird	Kuşun konumu, hızı, zıplaması ve çizimi
Pipe	Üst ve alt boru dikdörtgenleri, hareket ve çizim
Form1	Oyun döngüsü (Timer), klavye olayları, skor ve oyun durumu yönetimi

Kullanılan ders kavramları: sınıf/nesne kullanımı, Timer ile oyun döngüsü, klavye olayları (KeyDown), koşullar ve sayaçlar, dikdörtgen çarpışma kontrolü (IntersectsWith).

🛠️ Kullanılan Teknolojiler
C# / .NET 10
Windows Forms
Visual Studio 2022
Harici NuGet paketi kullanılmamıştır.
▶️ Kurulum ve Çalıştırma
Depoyu klonlayın veya Code → Download ZIP ile indirin.
ZIP ise klasöre çıkarın.
YMH219-FlappyBird.slnx dosyasını Visual Studio ile açın.
F5 tuşuna basarak çalıştırın.

Gereksinim: Windows ve ".NET masaüstü geliştirme" iş yükü yüklü Visual Studio.

⚠️ Bilinen Sınırlamalar / Geliştirme Notları
En yüksek skor dosyada saklanmamaktadır.
Ses efekti bulunmamaktadır.
Zorluk seviyesi yalnızca hız artışıyla sınırlıdır.
👤 Öğrenci Bilgileri
Ad Soyad: Melike Keke
Öğrenci No: 250541003

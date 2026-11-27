YMH219-FlappyBird

Windows Forms üzerinde C# ile geliştirilmiş, Flappy Bird benzeri basit bir masaüstü oyunu. Nesne Tabanlı Programlama (YMH 219) dersi uygulama ödevi olarak hazırlanmıştır.

Kullanılan Teknolojiler
C# / .NET 10
Windows Forms
Visual Studio 2022
Harici NuGet paketi kullanılmamıştır.
Kurulum ve Çalıştırma
Depoyu klonlayın veya ZIP olarak indirin.
YMH219-FlappyBird.slnx dosyasını Visual Studio ile açın.
F5 tuşuna basarak çalıştırın.

Gereksinim: .NET Desktop Development iş yükü yüklü Visual Studio ve Windows.

Temel Özellikler
Kuş SPACE veya ↑ tuşu ile zıplar, yer çekimi etkisiyle aşağı düşer.
Üç engel sağdan sola hareket eder; ekran dışına çıkan engel, rastgele yeni bir boşlukla yeniden konumlandırılır.
Kuş borulara, zemine veya tavana çarptığında oyun durur ve GAME OVER gösterilir.
Engeller geçildikçe skor artar.
Her 5 skorda oyun hızı artar.
Yeni Oyun butonu veya R tuşu ile oyun yeniden başlatılır.
Sınıf Yapısı
Bird: Kuşun konumu, hızı, zıplaması ve çizimi.
Pipe: Üst ve alt boru dikdörtgenleri, hareket ve çizim.
Form1: Oyun döngüsü (Timer), klavye olayları, skor ve oyun durumu yönetimi.
Ekran Görüntüleri
Oyun ekranı	gorsel1.png
Oyun ekranı	gorsel2.png
Bilinen Sınırlamalar / Geliştirme Notları
Yüksek skor dosyada saklanmamaktadır.
Ses efekti bulunmamaktadır.
Zorluk seviyesi yalnızca hız artışıyla sınırlıdır.
Öğrenci Bilgileri
Ad Soyad: Melike Keke
Öğrenci No: 250541003

# Akilli Ev Simulatoru

C# ile yazilmis konsol uygulamasidir. Hafta1, Hafta2 ve Hafta3 klasorleri her haftanin kodunu icerir.

CihazYoneticisi neden olusturuldu? Cihaz ekleme, bulma, listeleme, acma, kapatma ve ayarlama islerini Program sinifindan ayirmak icin. Program artik sadece menuyu yonetir.

CihazYoneticisi neden dogrudan KonsolBildirimServisi'ne bagli degildir? Cunku IBildirimServisi interface'ine baglidir. Boylece SMS gibi yeni bir bildirim yontemi eklendiginde CihazYoneticisi degismez.

Bildirim servisi neden constructor uzerinden verilmektedir? CihazYoneticisi servisi kendisi olusturmaz, disaridan alir. Hangi servisin kullanilacagina Program karar verir ve servis kolayca degistirilebilir.

Kullanilan SOLID prensipleri: Single Responsibility ile her sinif tek bir is yapar. Open/Closed ile yeni bildirim servisi veya cihaz eklemek icin mevcut kod degismez. Liskov Substitution ile her cihaz Cihaz yerine, her servis IBildirimServisi yerine kullanilabilir. Interface Segregation ile ayar ozelligi IAyarlanabilir'e ayrildi, GuvenlikSistemi kullanmadigi metodu uygulamaz. Dependency Inversion ile CihazYoneticisi somut sinifa degil soyutlamaya baglidir.

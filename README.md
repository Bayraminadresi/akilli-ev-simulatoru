# Akıllı Ev Simülatörü

C# ile yazılmış konsol uygulamasıdır. Hafta1, Hafta2 ve Hafta3 klasörleri her haftanın kodunu içerir.

-> Cihaz ekleme, bulma, listeleme, açma, kapatma ve ayarlama işlerini Program sınıfından ayırmak için. Program artık sadece menüyü yönetir.

-> IBildirimServisi interface'ine bağlıdır. Böylece SMS gibi yeni bir bildirim yöntemi eklendiğinde CihazYoneticisi değişmez.

-> CihazYoneticisi servisi kendisi oluşturmaz, dışarıdan alır. Hangi servisin kullanılacağına Program karar verir ve servis kolayca değiştirilebilir.

Kullanılan SOLID prensipleri: Single Responsibility ile her sınıf tek bir iş yapar. 
Open/Closed ile yeni bildirim servisi veya cihaz eklemek için mevcut kod değişmez. 
Liskov Substitution ile her cihaz Cihaz yerine, her servis IBildirimServisi yerine kullanılabilir. 
Interface Segregation ile ayar özelliği IAyarlanabilir'e ayrıldı, GuvenlikSistemi kullanmadığı metodu uygulamaz. 
Dependency Inversion ile CihazYoneticisi somut sınıfa değil soyutlamaya bağlıdır.

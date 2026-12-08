using System;
using System.Collections.Generic;

interface IBildirimServisi
{
    void Gonder(string mesaj);
}

interface IAyarlanabilir
{
    string AyarAraligi { get; }
    bool Ayarla(int deger);
    string AyarBilgisi();
    string AyarMesaji();
}

class KonsolBildirimServisi : IBildirimServisi
{
    public void Gonder(string mesaj)
    {
        Console.WriteLine("[BILDIRIM] " + mesaj);
    }
}

abstract class Cihaz
{
    private static int sonId = 0;

    public int Id { get; private set; }
    public string Ad { get; private set; }
    public bool AcikMi { get; private set; }

    public Cihaz(string ad)
    {
        sonId++;
        Id = sonId;
        Ad = ad;
        AcikMi = false;
    }

    public abstract string Tur { get; }

    public bool Ac()
    {
        if (AcikMi)
            return false;

        AcikMi = true;
        return true;
    }

    public bool Kapat()
    {
        if (!AcikMi)
            return false;

        AcikMi = false;
        return true;
    }

    public virtual string BilgiGetir()
    {
        string durum = AcikMi ? "Acik" : "Kapali";
        return "[" + Id + "] " + Ad + " (" + Tur + ") - " + durum;
    }
}

class Lamba : Cihaz, IAyarlanabilir
{
    public int Parlaklik { get; private set; }

    public Lamba(string ad) : base(ad)
    {
        Parlaklik = 100;
    }

    public override string Tur { get { return "Lamba"; } }

    public string AyarAraligi { get { return "0-100"; } }

    public bool Ayarla(int deger)
    {
        if (deger < 0 || deger > 100)
            return false;

        Parlaklik = deger;
        return true;
    }

    public string AyarBilgisi()
    {
        return "Parlaklik: %" + Parlaklik;
    }

    public string AyarMesaji()
    {
        return "%" + Parlaklik + " parlakliga";
    }

    public override string BilgiGetir()
    {
        return base.BilgiGetir() + " - " + AyarBilgisi();
    }
}

class Klima : Cihaz, IAyarlanabilir
{
    public int Sicaklik { get; private set; }

    public Klima(string ad) : base(ad)
    {
        Sicaklik = 24;
    }

    public override string Tur { get { return "Klima"; } }

    public string AyarAraligi { get { return "16-30"; } }

    public bool Ayarla(int deger)
    {
        if (deger < 16 || deger > 30)
            return false;

        Sicaklik = deger;
        return true;
    }

    public string AyarBilgisi()
    {
        return "Sicaklik: " + Sicaklik + " derece";
    }

    public string AyarMesaji()
    {
        return Sicaklik + " dereceye";
    }

    public override string BilgiGetir()
    {
        return base.BilgiGetir() + " - " + AyarBilgisi();
    }
}

class GuvenlikSistemi : Cihaz
{
    public GuvenlikSistemi(string ad) : base(ad) { }

    public override string Tur { get { return "Guvenlik Sistemi"; } }
}

class CihazYoneticisi
{
    private List<Cihaz> cihazlar = new List<Cihaz>();
    private IBildirimServisi bildirimServisi;

    public CihazYoneticisi(IBildirimServisi bildirimServisi)
    {
        this.bildirimServisi = bildirimServisi;
    }

    public void CihazEkle(Cihaz cihaz)
    {
        cihazlar.Add(cihaz);
        bildirimServisi.Gonder(cihaz.Ad + " eklendi.");
    }

    public Cihaz CihazBul(int id)
    {
        foreach (Cihaz cihaz in cihazlar)
        {
            if (cihaz.Id == id)
                return cihaz;
        }

        return null;
    }

    public void CihazlariListele()
    {
        if (cihazlar.Count == 0)
        {
            Console.WriteLine("Kayitli cihaz yok.");
            return;
        }

        foreach (Cihaz cihaz in cihazlar)
        {
            Console.WriteLine(cihaz.BilgiGetir());
        }
    }

    public void CihazAc(int id)
    {
        Cihaz cihaz = CihazBul(id);
        if (cihaz == null)
        {
            Console.WriteLine(id + " numarali cihaz bulunamadi.");
            return;
        }

        if (cihaz.Ac())
            bildirimServisi.Gonder(cihaz.Ad + " acildi.");
        else
            Console.WriteLine(cihaz.Ad + " zaten acik.");
    }

    public void CihazKapat(int id)
    {
        Cihaz cihaz = CihazBul(id);
        if (cihaz == null)
        {
            Console.WriteLine(id + " numarali cihaz bulunamadi.");
            return;
        }

        if (cihaz.Kapat())
            bildirimServisi.Gonder(cihaz.Ad + " kapatildi.");
        else
            Console.WriteLine(cihaz.Ad + " zaten kapali.");
    }

    public void CihazAyarla(int id, int deger)
    {
        Cihaz cihaz = CihazBul(id);
        if (cihaz == null)
        {
            Console.WriteLine(id + " numarali cihaz bulunamadi.");
            return;
        }

        IAyarlanabilir ayarlanabilir = cihaz as IAyarlanabilir;
        if (ayarlanabilir == null)
        {
            Console.WriteLine(cihaz.Ad + " ayarlanabilir bir cihaz degil.");
            return;
        }

        if (ayarlanabilir.Ayarla(deger))
            bildirimServisi.Gonder(cihaz.Ad + " " + ayarlanabilir.AyarMesaji() + " ayarlandi.");
        else
            Console.WriteLine("Gecersiz ayar. " + cihaz.Ad + " icin " + ayarlanabilir.AyarAraligi + " arasi deger giriniz.");
    }
}

class Program
{
    static void Main()
    {
        IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
        CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi);

        yonetici.CihazEkle(new Lamba("Salon Lambasi"));
        yonetici.CihazEkle(new Klima("Salon Klimasi"));
        yonetici.CihazEkle(new GuvenlikSistemi("Guvenlik Sistemi"));

        bool devam = true;

        while (devam)
        {
            Console.WriteLine();
            Console.WriteLine("===== AKILLI EV =====");
            Console.WriteLine("1- Cihaz ekle");
            Console.WriteLine("2- Cihazlari listele");
            Console.WriteLine("3- Cihaz ac");
            Console.WriteLine("4- Cihaz kapat");
            Console.WriteLine("5- Cihaz ayarla");
            Console.WriteLine("0- Cikis");
            Console.Write("Seciminiz: ");

            string secim = Console.ReadLine();
            Console.WriteLine();

            switch (secim)
            {
                case "1":
                    Cihaz yeniCihaz = CihazOlustur();
                    if (yeniCihaz != null)
                        yonetici.CihazEkle(yeniCihaz);
                    break;

                case "2":
                    yonetici.CihazlariListele();
                    break;

                case "3":
                    yonetici.CihazlariListele();
                    int acId;
                    if (SayiOku("Cihaz Id: ", out acId))
                        yonetici.CihazAc(acId);
                    break;

                case "4":
                    yonetici.CihazlariListele();
                    int kapatId;
                    if (SayiOku("Cihaz Id: ", out kapatId))
                        yonetici.CihazKapat(kapatId);
                    break;

                case "5":
                    yonetici.CihazlariListele();
                    int ayarId, deger;
                    if (SayiOku("Cihaz Id: ", out ayarId) && SayiOku("Yeni deger: ", out deger))
                        yonetici.CihazAyarla(ayarId, deger);
                    break;

                case "0":
                    devam = false;
                    break;

                default:
                    Console.WriteLine("Gecersiz secim.");
                    break;
            }
        }
    }

    static Cihaz CihazOlustur()
    {
        Console.WriteLine("1- Lamba  2- Klima  3- Guvenlik Sistemi");
        Console.Write("Cihaz turu: ");
        string tur = Console.ReadLine();

        Console.Write("Cihaz adi: ");
        string ad = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(ad))
        {
            Console.WriteLine("Cihaz adi bos olamaz.");
            return null;
        }

        switch (tur)
        {
            case "1": return new Lamba(ad);
            case "2": return new Klima(ad);
            case "3": return new GuvenlikSistemi(ad);
            default:
                Console.WriteLine("Gecersiz cihaz turu.");
                return null;
        }
    }

    static bool SayiOku(string mesaj, out int sayi)
    {
        Console.Write(mesaj);

        if (int.TryParse(Console.ReadLine(), out sayi))
            return true;

        Console.WriteLine("Gecersiz sayi girdiniz.");
        return false;
    }
}

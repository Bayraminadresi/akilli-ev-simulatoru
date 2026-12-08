using System;
using System.Collections.Generic;

interface IAyarlanabilir
{
    bool Ayarla(int deger);
    string AyarBilgisi();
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

class Program
{
    static List<Cihaz> cihazlar = new List<Cihaz>();

    static void Main()
    {
        cihazlar.Add(new Lamba("Salon Lambasi"));
        cihazlar.Add(new Klima("Salon Klimasi"));
        cihazlar.Add(new GuvenlikSistemi("Guvenlik Sistemi"));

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
                case "1": CihazEkle(); break;
                case "2": CihazlariListele(); break;
                case "3": CihazAc(); break;
                case "4": CihazKapat(); break;
                case "5": CihazAyarla(); break;
                case "0": devam = false; break;
                default: Console.WriteLine("Gecersiz secim."); break;
            }
        }
    }

    static void CihazEkle()
    {
        Console.WriteLine("1- Lamba  2- Klima  3- Guvenlik Sistemi");
        Console.Write("Cihaz turu: ");
        string tur = Console.ReadLine();

        Console.Write("Cihaz adi: ");
        string ad = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(ad))
        {
            Console.WriteLine("Cihaz adi bos olamaz.");
            return;
        }

        Cihaz yeniCihaz;

        switch (tur)
        {
            case "1": yeniCihaz = new Lamba(ad); break;
            case "2": yeniCihaz = new Klima(ad); break;
            case "3": yeniCihaz = new GuvenlikSistemi(ad); break;
            default:
                Console.WriteLine("Gecersiz cihaz turu.");
                return;
        }

        cihazlar.Add(yeniCihaz);
        Console.WriteLine(yeniCihaz.Ad + " eklendi.");
    }

    static void CihazlariListele()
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

    static Cihaz CihazSec()
    {
        CihazlariListele();
        Console.Write("Cihaz Id: ");

        int id;
        if (!int.TryParse(Console.ReadLine(), out id))
        {
            Console.WriteLine("Gecersiz Id.");
            return null;
        }

        foreach (Cihaz cihaz in cihazlar)
        {
            if (cihaz.Id == id)
                return cihaz;
        }

        Console.WriteLine(id + " numarali cihaz bulunamadi.");
        return null;
    }

    static void CihazAc()
    {
        Cihaz cihaz = CihazSec();
        if (cihaz == null)
            return;

        if (cihaz.Ac())
            Console.WriteLine(cihaz.Ad + " acildi.");
        else
            Console.WriteLine(cihaz.Ad + " zaten acik.");
    }

    static void CihazKapat()
    {
        Cihaz cihaz = CihazSec();
        if (cihaz == null)
            return;

        if (cihaz.Kapat())
            Console.WriteLine(cihaz.Ad + " kapatildi.");
        else
            Console.WriteLine(cihaz.Ad + " zaten kapali.");
    }

    static void CihazAyarla()
    {
        Cihaz cihaz = CihazSec();
        if (cihaz == null)
            return;

        IAyarlanabilir ayarlanabilir = cihaz as IAyarlanabilir;

        if (ayarlanabilir == null)
        {
            Console.WriteLine(cihaz.Ad + " ayarlanabilir bir cihaz degil.");
            return;
        }

        Console.Write("Yeni deger: ");

        int deger;
        if (!int.TryParse(Console.ReadLine(), out deger))
        {
            Console.WriteLine("Gecersiz deger.");
            return;
        }

        if (ayarlanabilir.Ayarla(deger))
            Console.WriteLine(cihaz.Ad + " ayarlandi. " + ayarlanabilir.AyarBilgisi());
        else
            Console.WriteLine("Gecersiz ayar. Lamba icin 0-100, klima icin 16-30 arasi deger giriniz.");
    }
}

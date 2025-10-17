// pbo week 7


//// buat kelas abstrak Kendaraan
// class Kendaraan menyimpan atribut nomor plat, merk, warna, harga sewa, dan durasi sewa
// class Kendaraan memiliki dua method abstrak untuk menghitung biaya sewa, yang di-override oleh kelas turunan
public abstract class Kendaraan
{
    private string nomorPlat;
    private string merk;
    private string warna;
    private double hargaSewa;
    private int durasiSewa;

    public Kendaraan(string nomorPlat, string merk, string warna, double hargaSewa, int durasiSewa)
    {
        this.nomorPlat = nomorPlat;
        this.merk = merk;
        this.warna = warna;
        this.hargaSewa = hargaSewa;
        this.durasiSewa = durasiSewa;
    }


    public string NomorPlat => nomorPlat;
    public string Merk => merk;
    public string Warna => warna;
    public double HargaSewa => hargaSewa;
    public int DurasiSewa => durasiSewa;

    public abstract double HitungBiayaSewa();
    public abstract double HitungBiayaSewa(int telat);
}

// lanjutkan dengan membuat kelas turunan yang isinya mobil, motor, dan bus
// masing2 kendaraan punya cara perhitungan biaya sewa yang berbe
// override method pada HitungBiayaSewa()
public class Mobil : Kendaraan
{
    private const double biayaAsuransi = 100000;
    private const double dendaPerHari = 50000;

    public Mobil(string nomorPlat, string merk, string warna, int lamaSewa)
        : base(nomorPlat, merk, warna, 300000, lamaSewa) { }

    public override double HitungBiayaSewa()
    {
        return HargaSewa * DurasiSewa + biayaAsuransi;
    }

    public override double HitungBiayaSewa(int telat)
    {
        return HitungBiayaSewa() + (telat * dendaPerHari);
    }
}

public class Motor : Kendaraan
{
    private const double diskonMotor = 50000;
    private const double dendaPerHari = 50000;

    public Motor(string nomorPlat, string merk, string warna, int lamaSewa)
        : base(nomorPlat, merk, warna, 100000, lamaSewa) { }

    public override double HitungBiayaSewa()
    {
        return (HargaSewa * DurasiSewa) - diskonMotor;
    }

    public override double HitungBiayaSewa(int telat)
    {
        return HitungBiayaSewa() + (telat * dendaPerHari);
    }
}


public class Bus : Kendaraan
{
    private const double biayaSopir = 200000;
    private const double dendaPerHari = 50000;

    public Bus(string nomorPlat, string merk, string warna, int LamaSewa)
        : base(nomorPlat, merk, warna, 500000, LamaSewa) { }

    public override double HitungBiayaSewa()
    {
        return HargaSewa * DurasiSewa + biayaSopir;
    }

    public override double HitungBiayaSewa(int telat)
    {
        return HitungBiayaSewa() + (telat * dendaPerHari);
    }
}

// setelah kelas turunan dibuat, siapkan struktur data untuk menyimpan objek kendaraan
// fungsi List<Kendaraan> untuk menampung berbagai jenis kendaraan

class Program
{
    static void Main()
    {
        List<Kendaraan> daftarKendaraan = new List<Kendaraan>();

        Console.Write("Masukkan jumlah kendaraan yang ingin disewa: ");
        int jumlah = int.Parse(Console.ReadLine());

        for (int i = 0; i < jumlah; i++)
        {
            Console.WriteLine($"\nData Kendaraan ke-{i + 1}");
            Console.Write("Jenis Kendaraan (Mobil/Motor/Bus): ");
            string jenis = Console.ReadLine().ToLower();

            Console.Write("Nomor Plat: ");
            string plat = Console.ReadLine();

            Console.Write("Merk: ");
            string merk = Console.ReadLine();

            Console.Write("Warna: ");
            string warna = Console.ReadLine();

            Console.Write("Durasi Sewa (hari): ");
            int durasi = int.Parse(Console.ReadLine());

            Kendaraan kendaraan = jenis switch
            {
                "mobil" => new Mobil(plat, merk, warna, durasi),
                "motor" => new Motor(plat, merk, warna, durasi),
                "bus" => new Bus(plat, merk, warna, durasi),
                _ => throw new Exception("Jenis kendaraan tidak valid.")
            };

            daftarKendaraan.Add(kendaraan);
        }

        Console.WriteLine("\nHASIL PERHITUNGAN BIAYA SEWA");

        foreach (var kendaraan in daftarKendaraan)
        {
            Console.Write($"Masukkan jumlah hari telat untuk {kendaraan.Merk} ({kendaraan.NomorPlat}), tekan Enter jika tidak telat: ");
            string inputTelat = Console.ReadLine();
            int telat = string.IsNullOrEmpty(inputTelat) ? 0 : int.Parse(inputTelat);

            double tanpaTelat = kendaraan.HitungBiayaSewa();
            double denganTelat = kendaraan.HitungBiayaSewa(telat);

            Console.WriteLine($"\nKendaraan: {kendaraan.Merk} - {kendaraan.NomorPlat}");
            Console.WriteLine($"Biaya sewa (tanpa telat): Rp{tanpaTelat:N0}");
            Console.WriteLine($"Biaya sewa (telat {telat} hari): Rp{denganTelat:N0}");
        }
    }
}

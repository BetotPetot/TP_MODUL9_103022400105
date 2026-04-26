using System;

class Program
{
    static void Main()
    {
        CovidConfig config = CovidConfig.LoadConfig();

        // Input 1
        Console.Write($"Berapa suhu badan anda saat ini? Dalam nilai {config.satuan_suhu}: ");
        double suhu = Convert.ToDouble(Console.ReadLine());

        // Input 2
        Console.Write("Berapa hari yang lalu (perkiraan) anda terakhir memiliki gejala demam? ");
        int hari = Convert.ToInt32(Console.ReadLine());

        bool suhuValid = false;

        // Cek suhu berdasarkan satuan yang digunakan
        if (config.satuan_suhu == "celcius")
        {
            suhuValid = suhu >= 36.5 && suhu <= 37.5;
        }
        else
        {
            suhuValid = suhu >= 97.7 && suhu <= 99.5;
        }

        // Cek hari berdasarkan batas yang ada di konfigurasi
        bool hariValid = hari < config.batas_hari_demam;

        // Output
        if (suhuValid && hariValid)
        {
            Console.WriteLine(config.pesan_diterima);
        }
        else
        {
            Console.WriteLine(config.pesan_ditolak);
        }

        // Panggil method ubah satuan 
        config.UbahSatuan();
        Console.WriteLine($"Satuan suhu sekarang: {config.satuan_suhu}");
    }
}
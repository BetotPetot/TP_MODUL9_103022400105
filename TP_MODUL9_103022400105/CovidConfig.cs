using System;
using System.IO;
using System.Text.Json;

public class CovidConfig
{
    // Properti untuk menyimpan konfigurasi COVID-19
    public string satuan_suhu { get; set; }
    public int batas_hari_demam { get; set; }
    public string pesan_ditolak { get; set; }
    public string pesan_diterima { get; set; }

    public static CovidConfig LoadConfig()
    {
        // Path ke file konfigurasi JSON
        string path = "covid_config.json";

        // Jika file konfigurasi tidak ditemukan, kembalikan nilai default sesuai soal
        if (!File.Exists(path))
        {
            // default value (sesuai soal)
            return new CovidConfig
            {
                satuan_suhu = "celcius",
                batas_hari_demam = 14,
                pesan_ditolak = "Anda tidak diperbolehkan masuk ke dalam gedung ini",
                pesan_diterima = "Anda dipersilahkan untuk masuk ke dalam gedung ini"
            };
        }

        // Membaca file konfigurasi dan mendeserialisasi ke objek CovidConfig
        string json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<CovidConfig>(json);
    }

    public void UbahSatuan()
    {
        // Mengubah satuan suhu antara celcius dan fahrenheit
        if (satuan_suhu == "celcius")
            satuan_suhu = "fahrenheit";
        else
            satuan_suhu = "celcius";
    }
}
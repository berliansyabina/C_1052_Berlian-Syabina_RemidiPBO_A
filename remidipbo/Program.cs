using System;

namespace UTSPBO
{
    abstract class PesananTransportasi
    {
        private string namaPenumpang;
        private string idPesanan;
        private string lokasiTujuan;

        public string NamaPenumpang
        {
            get { return namaPenumpang; }
            set { namaPenumpang = value; }
        }

        public string IdPesanan
        {
            get { return idPesanan; }
            set { idPesanan = value; }
        }

        public string LokasiTujuan
        {
            get { return lokasiTujuan; }
            set { lokasiTujuan = value; }
        }

        public PesananTransportasi(string nama, string id, string tujuan)
        {
            NamaPenumpang = nama; 
            IdPesanan = id;
            LokasiTujuan = tujuan;
        }

        public abstract double HitungTarif();

        public void TampilInfo()
        {
            Console.WriteLine($"Nama: {NamaPenumpang} | ID: {IdPesanan} | Tujuan: {LokasiTujuan}");
        }
    }

    class LayananMotor : PesananTransportasi
    {
        public double TarifPerKm { get; set; }
        public double JarakKm { get; set; }

        public LayananMotor(string nama, string id, string tujuan,
                            double tarifPerKm, double jarakKm)
            : base(nama, id, tujuan)
        {
            TarifPerKm = tarifPerKm;
            JarakKm = jarakKm;
        }

        public override double HitungTarif()
        {
            return JarakKm * TarifPerKm;
        }
    }

    class LayananMobil : PesananTransportasi
    {
        public double TarifPerKm { get; set; }
        public double BiayaTol { get; set; }
        public double JarakKm { get; set; }

        public LayananMobil(string nama, string id, string tujuan,
                            double tarifPerKm, double biayaTol, double jarakKm)
            : base(nama, id, tujuan)
        {
            TarifPerKm = tarifPerKm;
            BiayaTol = biayaTol;
            JarakKm = jarakKm;
        }

        public override double HitungTarif()
        {
            return (JarakKm * TarifPerKm) + BiayaTol;
        }
    }

    class RiwayatPerjalanan
    {
        private List<string> daftarPerjalanan = new List<string>();

        public void TambahPerjalanan(string jenisLayanan, double jarakKm, string tanggalPesan)
        {
            daftarPerjalanan.Add($"{jenisLayanan} | {jarakKm} km | {tanggalPesan}");
        }

        public void CetakRiwayat()
        {
            for (int i = 0; i < daftarPerjalanan.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {daftarPerjalanan[i]}");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            LayananMobil mobil = new LayananMobil(
                "Budi",
                "TRX01",
                "Stasiun",
                5000,
                15000,
                10
                );

            mobil.TampilInfo();
            Console.WriteLine($"Total: Rp {mobil.HitungTarif()}");

            RiwayatPerjalanan riwayat = new RiwayatPerjalanan();

            riwayat.TambahPerjalanan("Mobil", 10, "10-10-2025");

            riwayat.CetakRiwayat();

        }
    }
}
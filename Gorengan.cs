using System;

namespace EkonomiKreatif.Models
{
    // Class dasar
    public class Gorengan
    {
        private string nama;
        private int harga;

        // Constructor
        public Gorengan(string nama, int harga)
        {
            this.nama = nama;
            this.harga = harga;
        }

        // Encapsulation
        public string Nama
        {
            get { return nama; }
            set { nama = value; }
        }

        public int Harga
        {
            get { return harga; }
            set
            {
                if (value >= 0) harga = value;
            }
        }

        // Polymorphism (virtual)
        public virtual void TampilkanInfo()
        {
            Console.WriteLine($"{Nama} - Rp{Harga}");
        }
    }
}

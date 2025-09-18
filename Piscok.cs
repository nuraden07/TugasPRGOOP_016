using System;

namespace EkonomiKreatif.Models
{
    public class Piscok : Gorengan
    {
        public Piscok(string nama, int harga) : base(nama, harga) { }

        public override void TampilkanInfo()
        {
            Console.WriteLine($"{Nama} (Piscok) - Rp{Harga}");
        }
    }
}

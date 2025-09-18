using System;

namespace EkonomiKreatif.Models
{
    public class Risoles : Gorengan
    {
        public Risoles(string nama, int harga) : base(nama, harga) { }

        public override void TampilkanInfo()
        {
            Console.WriteLine($"{Nama} (Risoles Mayo) - Rp{Harga}");
        }
    }
}

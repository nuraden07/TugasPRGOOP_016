using System;

namespace EkonomiKreatif.Models
{
    // Inheritance
    public class TempeMendoan : Gorengan
    {
        public TempeMendoan(string nama, int harga) : base(nama, harga) { }

        // Overriding
        public override void TampilkanInfo()
        {
            Console.WriteLine($"{Nama} (Tempe Mendoan) - Rp{Harga}");
        }
    }
}

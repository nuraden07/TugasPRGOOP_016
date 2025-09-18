using System;
using EkonomiKreatif.Models;
using EkonomiKreatif.Services;

namespace EkonomiKreatif
{
    class Program
    {
        static void Main()
        {
            // Membuat objek gorengan
            TempeMendoan mendoan = new TempeMendoan("Tempe Mendoan", 2000);
            Risoles risoles = new Risoles("Risoles Mayo", 3000);

            // Membuat warung
            WarungEkonomiKreatif warung = new WarungEkonomiKreatif();
            warung.TambahMenu(mendoan);
            warung.TambahMenu(risoles);
            warung.TambahMenu(Piscok);

            warung.TampilkanMenu();
            warung.TampilkanMenu(true);

            Console.WriteLine("\nTekan sembarang tombol untuk keluar...");
            Console.ReadKey();
        }
    }
}

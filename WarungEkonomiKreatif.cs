using System;
using System.Collections.Generic;
using EkonomiKreatif.Models;

namespace EkonomiKreatif.Services
{
    // Composition
    public class WarungEkonomiKreatif
    {
        private List<Gorengan> daftar = new List<Gorengan>();

        public void TambahMenu(Gorengan g)
        {
            daftar.Add(g);
        }

        // Overloading
        public void TampilkanMenu()
        {
            Console.WriteLine("\n=== Menu Gorengan Ekonomi Kreatif ===");
            foreach (var item in daftar)
            {
                Console.WriteLine($"{item.Nama} - Rp{item.Harga}");
            }
        }

        public void TampilkanMenu(bool detail)
        {
            Console.WriteLine("\n=== Menu Gorengan (Detail) ===");
            foreach (var item in daftar)
            {
                item.TampilkanInfo();
            }
        }
    }
}

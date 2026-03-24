using System;
using System.Collections.Generic;
using System.Text;

namespace Modul4_103022400126
{
    public class KodePaket
    {
        public string getKodePaket(string namaPaket)
        {
            // Implementasi Table Driven menggunakan Dictionary
            Dictionary<string, string> tabelPaket = new Dictionary<string, string>()
            {
                {"Basic", "P201"},
                {"Standard", "P202"},
                {"Premium", "P203"},
                {"Unlimited", "P204"},
                {"Gaming", "P205"},
                {"Streaming", "P206"},
                {"Family", "P207"},
                {"Business", "P208"},
                {"Student", "P209"},
                {"Traveler", "P210"}
            };

            // Mengecek apakah nama paket ada di dalam tabel
            if (tabelPaket.ContainsKey(namaPaket))
            {
                return tabelPaket[namaPaket];
            }
            else
            {
                return "Kode Paket tidak ditemukan";
            }
        }
    }
}

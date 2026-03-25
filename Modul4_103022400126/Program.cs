using System;

namespace Modul4_103022400126
{
    class Program
    {
       static void Main(String[] args)
        {
            Console.WriteLine("PEGUJIAN KODE PAKET");

            KodePaket paket = new KodePaket();

            Console.WriteLine("Kode Paket Basic    : " + paket.getKodePaket("Basic"));
            Console.WriteLine("Kode Paket Gaming    : " + paket.getKodePaket("Gaming"));
            Console.WriteLine("Kode Paket Traveler    : " + paket.getKodePaket("Traveler"));
            Console.WriteLine();

            Console.WriteLine("PENGUJIAN MESIN KOPI");

            MesinKopi mesin = new MesinKopi();

            mesin.UbahState(MesinKopi.Trigger.POWER_ON);
            mesin.UbahState(MesinKopi.Trigger.START_BREW);
            mesin.UbahState(MesinKopi.Trigger.FINISH_BREW);
            mesin.UbahState(MesinKopi.Trigger.START_MAINTENANCE);
            mesin.UbahState(MesinKopi.Trigger.FINISH_MAINTENANCE);
            mesin.UbahState(MesinKopi.Trigger.POWER_OFF);

            Console.WriteLine("simulasi invalid");
            mesin.UbahState(MesinKopi.Trigger.START_BREW);
            Console.ReadLine();


        }
    }
}
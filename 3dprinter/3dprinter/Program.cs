using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using Microsoft.SqlServer.Server;

namespace _3dprinter
{
    internal class Program
    {
        class Modell
        {
            public string Nev;
            public int Tomeg;
            public int Tamasz;
            public string kerdes;
            public int max;
            public int min;
            public string terv;

        }


        static void Main(string[] args)
        {

            List<Modell> modellek = new List<Modell>();



            Modell elso = new Modell();
            elso.Nev = "Sárkányfigura";
            elso.Tomeg = 36;
            elso.Tamasz = 4;
            modellek.Add(elso);

            Modell masodik = new Modell();
            masodik.Nev = "Telefonállvány";
            masodik.Tomeg = 55;
            masodik.Tamasz = 5;
            modellek.Add(masodik);

            Modell harmadik = new Modell();
            harmadik.Nev = "Kulcstartó";
            harmadik.Tomeg = 8;
            harmadik.Tamasz = 2;
            modellek.Add(harmadik);



            while (true)
            {

                Console.WriteLine("1 - én választok  2 - Sorsolj  3 - új elem  0 - Kilépés");
                int valasztas = int.Parse(Console.ReadLine());


                switch (valasztas)
                {
                    case 1:
                        Nevek();
                        string kereses = Console.ReadLine();
                        Keres(kereses);
                        string kerdes = "Hány gramm anyag maradt a tekercsen? (1–2000)";
                        int tekercs = szamotker(kerdes, 2000, 1);
                        Modell valasztott = null;
                        foreach (Modell m in modellek)
                        {
                            if (m.Nev == kereses)
                            {
                                valasztott = m;
                            }


                        }
                        int darab = NyomatDb(valasztott, tekercs);
                        Console.WriteLine("Ennyi db nyomtatható: " + darab);
                        break;
                    case 2:
                        Random random = new Random();
                        int veletlen = random.Next(0, modellek.Count);
                        Console.WriteLine("A sorsolás eredménye: " + modellek[veletlen].Nev);
                        string terv2 = modellek[veletlen].Nev;
                        string kerdes2 = "Hány gramm anyag maradt a tekercsen? (1–2000)";
                        int tekercs2 = szamotker(kerdes2, 2000, 1);
                        Modell valasztott2 = modellek.Find(m => m.Nev == terv2);
                        int darab2 = NyomatDb(valasztott2, tekercs2);
                        Console.WriteLine("Ennyi db nyomtatható: " + darab2);
                        break;
                    case 3:
                        Felvesz();
                        break;
                    case 0:
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Nem létező parancs");
                        break;



                }

            }

            void Nevek()
            {
                foreach (Modell x in modellek)
                {
                    Console.WriteLine($"{x.Nev}");
                }
            }

            void Keres(string kereses2)
            {

                int x = 0;
                int rossz = 0;
                foreach (Modell Nev in modellek)
                {
                    if (kereses2 != modellek[x].Nev)
                    {
                        rossz++;
                    }
                    x++;
                }
                if (rossz == modellek.Count)
                {
                    Console.WriteLine("Hibás adat, próbáld újra");
                    kereses2 = Console.ReadLine();

                }
                else
                {

                    return;
                }

            }

            void Felvesz()
            {
                while (true)
                {
                    Console.Write("Add meg a modell nevét: ");
                    string nev = Console.ReadLine();

                    Modell ujModell = new Modell();
                    ujModell.Nev = nev;

                    Console.Write("Add meg a tömegét: ");
                    ujModell.Tomeg = int.Parse(Console.ReadLine());

                    Console.Write("Add meg a támaszok számát: ");
                    ujModell.Tamasz = int.Parse(Console.ReadLine());

                    modellek.Add(ujModell);
                    Console.WriteLine("Modell sikeresen hozzáadva!\n");
                    break;
                }
                Console.WriteLine("\nA rögzített modellek:");
                foreach (Modell m in modellek)
                {
                    Console.WriteLine($"Név: {m.Nev}, Tömeg: {m.Tomeg}, Támasz: {m.Tamasz}");
                }

            }


        }


        static int szamotker(string kerdes, int max, int min)
        {
            int szam;
            Console.WriteLine(kerdes);

            while (int.TryParse(Console.ReadLine(), out szam))
                if (szam < min || szam > max)
                {
                    Console.WriteLine("Hibás adat!");
                    Console.WriteLine(kerdes);
                }
                else
                {
                    break;
                }
            return szam;
        }

        static int NyomatDb(Modell terv, int tekercs)
        {
            int egy = terv.Tomeg + terv.Tamasz;
            return tekercs / egy;

        }
    }
}

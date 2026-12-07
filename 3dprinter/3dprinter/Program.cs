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


            Console.WriteLine("Köszöntjük!");
            while (true)
            {
                
                System.Threading.Thread.Sleep(1000);
                Console.WriteLine("1 - én választok  2 - Sorsolj  3 - új elem  0 - Kilépés");
                int valasztas = int.Parse(Console.ReadLine());


                switch (valasztas)
                {
                    case 1:
                        Nevek();
                        System.Threading.Thread.Sleep(1000);
                        Console.WriteLine("Írja be a modell nevét:");
                        string kereses = Console.ReadLine();
                        bool y = true;
                        while (y)
                        {

                            int x = 0;
                            int rossz = 0;
                            foreach (Modell Nev in modellek)
                            {
                                if (kereses != modellek[x].Nev)
                                {
                                    rossz++;
                                }
                                x++;
                            }
                            if (rossz < modellek.Count)
                            {
                                
                                string kerdes = "Hány gramm anyag van a tekercsen? (1–2000)";
                                System.Threading.Thread.Sleep(1000);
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
                                System.Threading.Thread.Sleep(1000);
                                Console.WriteLine("Ennyi db nyomtatható: " + darab);
                                break;
                            }
                            while (rossz == modellek.Count)
                            {
                                Console.WriteLine("Hibás adat, próbáld újra");
                                kereses = Console.ReadLine();
                                rossz = 0;
                                

                            }

                        }
                        break;
                    case 2:
                        System.Threading.Thread.Sleep(1000);
                        Random random = new Random();
                        int veletlen = random.Next(0, modellek.Count);
                        Console.WriteLine("A sorsolás eredménye: " + modellek[veletlen].Nev);
                        string terv2 = modellek[veletlen].Nev;
                        System.Threading.Thread.Sleep(1000);
                        string kerdes2 = "Hány gramm anyag maradt a tekercsen? (1–2000)";
                        int tekercs2 = szamotker(kerdes2, 2000, 1);
                        Modell valasztott2 = modellek.Find(m => m.Nev == terv2);
                        int darab2 = NyomatDb(valasztott2, tekercs2);
                        System.Threading.Thread.Sleep(1000);
                        Console.WriteLine("Ennyi db nyomtatható: " + darab2);
                        break;
                    case 3:
                        System.Threading.Thread.Sleep(1000);
                        Felvesz();
                        break;
                    case 0:
                        System.Threading.Thread.Sleep(1000);
                        Console.WriteLine("Viszontlátásra!");
                        System.Threading.Thread.Sleep(1000);
                        Environment.Exit(0);

                        break;
                    default:
                        Console.WriteLine("Nem létező parancs");
                        break;



                }

            }

            void Nevek()
            {
                Console.WriteLine("A 3d modellek neveinek listája:");
                System.Threading.Thread.Sleep(1000);
                foreach (Modell x in modellek)
                {
                    Console.WriteLine($"{x.Nev}");
                    System.Threading.Thread.Sleep(500);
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

                    Console.Write("Adja meg a modell tömegét: ");
                    bool kiskutya = int.TryParse(Console.ReadLine(), out int valami);
                    bool nagykutya = true;
                    while (nagykutya)
                    {
                        if (kiskutya == true)
                        {
                            ujModell.Tomeg = valami;
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Hibás adat, próbáld újra!");
                            kiskutya = int.TryParse(Console.ReadLine(), out valami);
                        }
                    }


                    Console.Write("Adja meg a támasz tömegét: ");
                    bool kiskutya2 = int.TryParse(Console.ReadLine(), out int valami2);
                    bool nagykutya2 = true;
                    while (nagykutya2)
                    {
                        if (kiskutya2 == true)
                        {
                            ujModell.Tamasz = valami2;
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Hibás adat, próbáld újra!");
                            kiskutya2 = int.TryParse(Console.ReadLine(), out valami2);
                        }
                    }

                    System.Threading.Thread.Sleep(1000);
                    modellek.Add(ujModell);
                    Console.WriteLine("Modell sikeresen hozzáadva!\n");
                    break;
                }
                System.Threading.Thread.Sleep(1000);
                Console.WriteLine("\nA rögzített modellek:");
                System.Threading.Thread.Sleep(1000);
                foreach (Modell m in modellek)
                {
                    Console.WriteLine($"Név: {m.Nev}, Tömeg: {m.Tomeg}, Támasz: {m.Tamasz}");
                    System.Threading.Thread.Sleep(700);
                }
                Console.WriteLine("");
            }


        }


        static int szamotker(string kerdes, int max, int min)
        {
            int szam;
            Console.WriteLine(kerdes);
            bool kiskutya3 = int.TryParse(Console.ReadLine(), out szam);
            bool nagykutya3 = true;
            bool cica = true;
            while (nagykutya3)
            {
                if (kiskutya3 == true)
                {
                    while (cica)
                    {

                        if (szam < min || szam > max)
                        {
                            Console.WriteLine("Hibás adat!");
                            szam = Convert.ToInt32(Console.ReadLine());
                        }
                        else
                        {
                            cica = false;
                        }
                       
                    }
                    break;
                }
                else
                {
                    Console.WriteLine("Hibás adat, próbáld újra!");
                    kiskutya3 = int.TryParse(Console.ReadLine(), out szam);
                }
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

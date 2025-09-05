using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Põhikonstrukstsioonid_Ckeel
{
    internal class StartClass
    {

        public static void Main(string[] args)

        {
            Console.OutputEncoding = Encoding.UTF8;
            Random rnd = new Random();
            //2. Osa Valikud
            int kuu_number = rnd.Next(1, 12);
            string nimetus = Osa1_Funktsioonid.Kuu_nimetus(kuu_number);
            Console.WriteLine($"Nr: {kuu_number}-{nimetus}");
            Console.WriteLine("Kas tahad dekodeerida arv->nimetusse?");
            string vastus = Console.ReadLine();
            if (vastus.ToLower() != "jah")
            {
                Console.WriteLine("Ei taha, siis ei taha");
            }
            else
            {
                try
                {
                    Console.Write("Nr: ");
                    kuu_number=int.Parse(Console.ReadLine());
                    Console.WriteLine(Osa1_Funktsioonid.Hooaeg(kuu_number));

                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }

            }





            Console.WriteLine("Mis sinu nimi on?");
            string vast =Console.ReadLine();
            if (vast.ToLower() !="jukku")
            {
                Console.WriteLine("Ei lähe kinoo :( ");
            }
            else
            {
                Console.WriteLine("Lähme Jukkuga kinno");
            }


            Console.WriteLine("Kas tahad pileti osta?");
            string vastus1 = Console.ReadLine();
            if(vastus1.ToLower() != "jah")
            {
                Console.WriteLine("Siis mine ära");
            }
            else
            {
                try
                {
                    Console.Write("Kui vana sa oled?");
                    int vanus=int.Parse(Console.ReadLine());
                    Console.WriteLine(Osa1_Funktsioonid.Kinno(vanus));
                }
                catch (Exception)
                {

                    throw;
                }
            }


            Console.WriteLine("Mis sinu nimi on?");
            string nimi1 = Console.ReadLine();
            Console.WriteLine("Mis sinu nimi on?");
            string nimi2 = Console.ReadLine();
            if (nimi1 == "Marek" || nimi2 == "Mark")
            {
                Console.WriteLine("Te olete pinginaabrid");
            }
            else
            {
                Console.WriteLine("Te ei ole pinginaabrid");
            }

            Console.WriteLine("Mis on teie seina pikkus?");
            Console.ReadLine();















            ////I. Osa. Andmetüübid, Alamfunktsioon
            //Console.OutputEncoding = Encoding.UTF8;

            //Console.BackgroundColor = ConsoleColor.Green;
            //Console.ForegroundColor = ConsoleColor.Blue;


            //Console.WriteLine("Tere tulemast!, mis on sinu numi?");
            //string tekst=Console.ReadLine();
            //Console.WriteLine($"{tekst}, Rõõm sind näha!");
            //int a = 1000;
            //char taht = 'A';
            //Console.Write($"Esimene arv on {a}, sisesta b=...");
            //int b = int.Parse(Console.ReadLine());
            //Console.WriteLine($"Esimene arv on {0}, sisesta {1}. Summa on {2}",a,b,a + b);
            //Console.WriteLine("Ujukomaarv");
            //double d = double.Parse(Console.ReadLine());
            //Console.WriteLine(d);
            //float f = float.Parse(Console.ReadLine());
            //Console.WriteLine(f);
            //bool t = true;

            //a = rnd.Next(-100,200);
            //Console.WriteLine(a);

            //float vastus = Osa1_Funktsioonid.Kalkulaator(f, a);
            //Console.WriteLine($"Kalkulatori tulemus: {vastus}");



        }

    }
}

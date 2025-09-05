using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Põhikonstrukstsioonid_Ckeel
{
    internal class Osa1_Funktsioonid
    {
        public static float Kalkulaator(float arv1, float arv2)
        {
            float k = arv1 * arv2;
            return k;
        }
        public static string Kuu_nimetus(int kuu_nr)
        {
            string kuu = "";
            switch (kuu_nr)
            {
                case 1: kuu = "Jaanuar"; break;
                case 2: kuu = "JVeebruar"; break;
                case 3: kuu = "Märts"; break;
                case 4: kuu = "Aprill"; break;
                case 5: kuu = "Mail"; break;
                case 6: kuu = "Juuni"; break;
                case 7: kuu = "Juuuli"; break;
                case 8: kuu = "August"; break;
                case 9: kuu = "September"; break;
                case 10: kuu = "Oktoober"; break;
                case 11: kuu = "November"; break;
                case 12: kuu = "Detsember"; break;

                default:
                    kuu = "BBC?";
                    break;
            }
            return kuu;
        }
        public static string Hooaeg(int kuu_nr)
        {
            string hoo = "";
            if (kuu_nr == 1 || kuu_nr == 2 || kuu_nr == 12) ///&& - and, || - or
            {
                hoo = "Talv";
            }
            else if (kuu_nr > 2 && kuu_nr < 6) // 3,4,5
            {
                hoo = "Kevad";
            }
            else if (kuu_nr > 5 && kuu_nr < 9) //6,7,8
            {
                hoo = "Suvi";
            }
            else if (kuu_nr > 8 && kuu_nr < 12) //9, 10 ,11
            {
                hoo = "Sügis";
            }
            else
            {
                hoo = "BBS?";
            }
            return hoo;
        }
        public static string Kinno(int vanus)
        {
            string hind = "";
            if (vanus > 0 && vanus < 7)
            {
                hind = "Pilet on tasuta";
            }
            else if (vanus > 6 && vanus < 15)
            {
                hind = "Lastepilet";
            }
            else if (vanus > 14 && vanus < 66)
            {
                hind = "Täispilet";
            }
            else if (vanus > 66)
            {
                hind = "Sooduspilet";
            }
            else if (vanus < 0 && vanus > 100)
            {
                hind = "Viga andmetega";
            }
            else
            {
                hind = "????";
            }
            return hind;
        }
        public static string Pinginaabrid(string nimi)
        {
            string naabrinimi = "";
            if (nimi == "Marek" || nimi == "Mark")
            {
                naabrinimi = "Täna te olete pinginaabrid";
            }
            else
            {
                naabrinimi = "Täna tee ei ole pinginaabrid";
            }
            return naabrinimi;
        }

        public static float Remont(float pikkus, float laius)
        {
            float S = pikkus * laius;
            return S;
        }
            
            


        


    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace KontrolltooIvanov
{
    public class AndmeFunktsioonid
    {
        public static void RiigiOtsing()
        {
            Dictionary<string, string> Riigid = new Dictionary<string, string>();
            Riigid.Add("EE", "Eesti");
            Riigid.Add("FI", "Soome");
            Console.WriteLine("Palun sisesta RiigiKood");
            string otsi = Console.ReadLine();
            foreach(KeyValuePair<string, string> paar in Riigid)
            {
                if (paar.Key == otsi)
                {
                    Console.WriteLine("Riik on: " + paar.Value);
                }
                
            }

            foreach (KeyValuePair<string, string> paar in Riigid)
            {
                Console.WriteLine(paar);
            }
            
        }
        public static void LoeJaArvuta()
        {
            try
            {
                string path = @"..\..\..\arvud.txt";
                StreamReader text = new StreamReader(path);
                string laused = text.ReadToEnd();
                laused.Split(",");
                text.Close();
                
            }
            catch (Exception)
            {
                Console.WriteLine("Mingi viga failiga");
            }
        }

        public static void Autopargihaldus()
        {
            List<Auto> autod = new List<Auto>();
            autod.Add(new Auto { Mudel = "Toyota", KutuseKulu = 5.5, PaagisOnKutust = 40 });
            autod.Add(new Auto { Mudel = "Audi", KutuseKulu = 6.6, PaagisOnKutust = 50 });
            autod.Add(new Auto { Mudel = "BMW", KutuseKulu = 6.5, PaagisOnKutust = 77 });
            
        }

    }
}

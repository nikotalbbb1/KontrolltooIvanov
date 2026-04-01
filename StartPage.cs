using KontrolltooIvanov;

public class StartPage
{
    public static void Main(string[] args)
    {
        bool tööta = true;

        while (tööta)
        {
            Console.WriteLine("1.  Logi pidamine (Failikirjutamine)");
            Console.WriteLine("2.  Sõnastik ja Otsing (Dictionary)");
            Console.WriteLine("3.  Failist lugemine ja analüüs");
            Console.WriteLine("4.  Oma Klassi loomine");
            Console.WriteLine("5. Autopargi haldus (List ja loogika)");

            string valik = Console.ReadLine();
            Console.WriteLine();
            switch (valik)
            {
                case "1":
                    break;
                case "2":
                    AndmeFunktsioonid.RiigiOtsing();
                    break;
                case "3":
                    AndmeFunktsioonid.LoeJaArvuta();
                    break;
                case "4":
                    Console.WriteLine("Mitu liitrid paagis on?");
                    double paagisOnKutust = double.Parse(Console.ReadLine());
                    Console.WriteLine("Aga kui palju kulu?");
                    double kutuseKulu = double.Parse(Console.ReadLine());
                    Auto.ArvutaSoiduulatus( paagisOnKutust,  kutuseKulu);
                    double tulem = Auto.ArvutaSoiduulatus(paagisOnKutust, kutuseKulu);
                    Console.WriteLine(tulem);
                    break;
                case "5":
                    break;
            }
        }
    }
}
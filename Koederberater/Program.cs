namespace Koederberater
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Willkommen beim Köder-Berater!");
            Console.WriteLine();

            Console.WriteLine("Welche Fischart möchtest du fangen?");
            Console.WriteLine("1 = Forelle");
            Console.WriteLine("2 = Hecht");
            Console.WriteLine("3 = Barsch");
            Console.Write("Deine Auswahl: ");

            int fisch = int.Parse(Console.ReadLine());

            Console.WriteLine();
            Console.WriteLine("Welche Angelmethode möchtest du verwenden?");
            Console.WriteLine("1 = Spinnfischen");
            Console.WriteLine("2 = Grundangeln");
            Console.WriteLine("3 = Zapfenfischen");
            Console.Write("Deine Auswahl: ");

            int methode = int.Parse(Console.ReadLine());

            string koeder = "";

            if (fisch == 1)
            {
                if (methode == 1)
                    koeder = "Kleiner Spinner";
                else if (methode == 2)
                    koeder = "Wurm";
                else if (methode == 3)
                    koeder = "Made";
            }
            else if (fisch == 2)
            {
                if (methode == 1)
                    koeder = "Gummifisch";
                else if (methode == 2)
                    koeder = "Köderfisch";
                else if (methode == 3)
                    koeder = "Toter Köderfisch";
            }
            else if (fisch == 3)
            {
                if (methode == 1)
                    koeder = "Kleiner Gummifisch";
                else if (methode == 2)
                    koeder = "Wurm";
                else if (methode == 3)
                    koeder = "Made";
            }

            if (koeder != "")
            {
                Console.WriteLine();
                Console.WriteLine("Dein empfohlener Köder ist: " + koeder);
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Ungültige Eingabe!");
            }
        }
    }
}
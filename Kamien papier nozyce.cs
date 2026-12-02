
using System;

class Program
{
    static void Main()
    {
        Random los = new Random();

        while (true)
        {
            Console.WriteLine("\n=== PAPIER KAMIEN NOZYCE ===");

            Console.WriteLine("1 - Papier");
            Console.WriteLine("2 - Kamien");
            Console.WriteLine("3 - Nozyce");
            Console.WriteLine("0 - Wyjscie");

            Console.Write("Wybierz: ");

            int gracz;

            if (!int.TryParse(Console.ReadLine(), out gracz))
            {
                Console.WriteLine("Wpisz poprawna liczbe brat!");
                continue;
            }

            if (gracz == 0)
            {
                Console.WriteLine("Koniec z tymi gierkami!");
                break;
            }

            if (gracz < 1 || gracz > 3)
            {
                Console.WriteLine("Brat nie troluj wpisz poprawna liczbe!");
                continue;
            }

            int komputer = los.Next(1, 4);

            string[] opcje = { "", "Papier", "Kamien", "Nozyce" };

            Console.WriteLine("\nTy: " + opcje[gracz]);
            Console.WriteLine("Komputer: " + opcje[komputer]);

            if (gracz == komputer)
            {
                Console.WriteLine("Krawat znaczy tie!");
            }
            else if (
                (gracz == 1 && komputer == 2) ||
                (gracz == 2 && komputer == 3) ||
                (gracz == 3 && komputer == 1))
            {
                Console.WriteLine("Tu ci siadlo!");
            }
            else
            {
                Console.WriteLine("Lipton lezysz w rowie!");
            }

            Console.WriteLine("\nGraj dalej bo to jak hazard to nie przestawaj!");
        }
    }
}

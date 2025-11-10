using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Program
{
    public static void Main()
    {
        int[] dane = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        // Utworzenie obiektu Sumator
        Sumator sumator = new Sumator(dane);

        Console.WriteLine("------------------------------------------");

        // 1. Test metod obliczeniowych
        Console.WriteLine($"Liczba elementów: {sumator.IleElementow()}"); // 10
        Console.WriteLine($"Suma wszystkich liczb: {sumator.Suma()}"); // 55
        Console.WriteLine($"Suma liczb podzielnych przez 2 (parzystych): {sumator.SumaPodziel2()}"); // 2+4+6+8+10 = 30

        sumator.WypiszWszystkieElementy();

        // 2. Testowanie metody WypiszElementyWZakresie z poprawnymi indeksami
        Console.WriteLine("\n--- Testowanie zakresów ---");
        sumator.WypiszElementyWZakresie(2, 5); // Oczekiwane: [3, 4, 5, 6]

        // 3. Testowanie metody WypiszElementyWZakresie z wyjściem poza dolny zakres
        sumator.WypiszElementyWZakresie(-5, 3); // Oczekiwane: [1, 2, 3, 4]

        // 4. Testowanie metody WypiszElementyWZakresie z wyjściem poza górny zakres
        sumator.WypiszElementyWZakresie(7, 20); // Oczekiwane: [8, 9, 10]

        // 5. Testowanie metody WypiszElementyWZakresie z zamienionymi indeksami
        sumator.WypiszElementyWZakresie(8, 5); // Oczekiwane: [Brak elementów...]
    }
}
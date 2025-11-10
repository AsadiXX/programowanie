using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
public class Program
{
    public static void Main()
    {
        // 1. Utworzenie konta zgodnie z przykładem
        Console.WriteLine("--- Test 1: Poprawne operacje ---");
        BankAccount konto = new BankAccount("Jan Kowalski", 1000m);
        // Użycie 'm' oznacza typ decimal

        konto.Wplata(500m); // Powinno zwiększyć saldo do 1500
        konto.Wyplata(200m); // Powinno zmniejszyć saldo do 1300

        // Wyświetlenie ostatecznego salda
        Console.WriteLine($"Ostateczne saldo konta {konto.Wlasciciel}: {konto.Saldo:C}");

        Console.WriteLine("\n--- Test 2: Próba nieudanej wypłaty ---");
        // 2. Próba wypłaty większej niż saldo
        konto.Wyplata(2000m); // Powinno zwrócić błąd niewystarczających środków
        Console.WriteLine($"Saldo po nieudanej próbie: {konto.Saldo:C}"); // Saldo powinno pozostać 1300

        Console.WriteLine("\n--- Test 3: Próba bezpośredniej modyfikacji salda (Niedozwolone!) ---");
        // Próba bezpośredniej modyfikacji (to się nie skompiluje):
        // konto.Saldo = 5000m; 
        Console.WriteLine("Próba 'konto.Saldo = 5000m;' spowodowałaby błąd kompilacji, ponieważ Saldo jest tylko do odczytu (brak 'set').");
    }
}
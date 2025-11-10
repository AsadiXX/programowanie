using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("--- Operacje na Obiekcie 1 (liczba1) ---");
        // Utworzenie obiektu z wartością początkową 10.5
        Licz liczba1 = new Licz(10.5);

        liczba1.Dodaj(5.2);
        liczba1.Odejmij(3.1);

        // Wypisanie stanu obiektu
        liczba1.WypiszStan();

        Console.WriteLine("\n--- Operacje na Obiekcie 2 (liczba2) ---");
        // Utworzenie obiektu z wartością początkową 100
        Licz liczba2 = new Licz(100);

        liczba2.Odejmij(40);
        liczba2.Dodaj(15.75);

        // Wypisanie stanu obiektu
        liczba2.WypiszStan();

        Console.WriteLine("\n--- Wypisanie ostatecznych stanów ---");
        liczba1.WypiszStan();
        liczba2.WypiszStan();

        // UWAGA: Próba dostępu do prywatnego pola zakończy się błędem kompilacji:
        // double x = liczba1.value; // BŁĄD! 'value' jest niedostępne z powodu poziomu ochrony.
    }
}
using System;
using System.Linq; // Niezbędne do użycia metody Sum()

public class Sumator
{
    // Prywatne pole przechowujące tablicę liczb
    private readonly int[] Liczby;

    /// <summary>
    /// Konstruktor inicjujący Sumator z podaną tablicą liczb.
    /// </summary>
    /// <param name="tablica">Tablica liczb całkowitych.</param>
    public Sumator(int[] tablica)
    {
        // Sprawdzenie, czy tablica nie jest nullem
        if (tablica == null)
        {
            this.Liczby = new int[0]; // Inicjalizacja pustej tablicy w przypadku nulla
        }
        else
        {
            this.Liczby = tablica;
        }
        Console.WriteLine($"Utworzono Sumator. Liczba elementów: {this.Liczby.Length}");
    }

    // --------------------------------------------------------------------
    // Metody obliczeniowe
    // --------------------------------------------------------------------

    /// <summary>
    /// Zwraca sumę wszystkich liczb z pola Liczby.
    /// </summary>
    /// <returns>Suma wszystkich elementów tablicy.</returns>
    public int Suma()
    {
        // Użycie metody Sum() z LINQ dla prostszego obliczenia sumy
        return Liczby.Sum();
    }

    /// <summary>
    /// Zwraca sumę liczb z tablicy, które są podzielne przez 2 (parzyste).
    /// </summary>
    /// <returns>Suma parzystych elementów tablicy.</returns>
    public int SumaPodziel2()
    {
        int sumaParzystych = 0;
        foreach (int liczba in Liczby)
        {
            if (liczba % 2 == 0) // Sprawdzenie, czy liczba jest parzysta
            {
                sumaParzystych += liczba;
            }
        }
        return sumaParzystych;

        // Alternatywa z LINQ:
        // return Liczby.Where(x => x % 2 == 0).Sum();
    }

    // --------------------------------------------------------------------
    // Metody informacyjne
    // --------------------------------------------------------------------

    /// <summary>
    /// Zwraca liczbę elementów w tablicy.
    /// </summary>
    /// <returns>Liczba elementów tablicy.</returns>
    public int IleElementow()
    {
        return Liczby.Length;
    }

    /// <summary>
    /// Wypisuje wszystkie elementy tablicy.
    /// </summary>
    public void WypiszWszystkieElementy()
    {
        Console.WriteLine($"\nElementy tablicy ({IleElementow()}):");
        if (Liczby.Length == 0)
        {
            Console.WriteLine("[Brak elementów]");
        }
        else
        {
            // Łączy elementy tablicy w jeden string oddzielony przecinkami
            Console.WriteLine($"[{string.Join(", ", Liczby)}]");
        }
    }

    /// <summary>
    /// Wypisuje elementy tablicy o indeksach z podanego zakresu.
    /// Pomija te elementy, których indeksy wykraczają poza zakres.
    /// </summary>
    /// <param name="lowIndex">Dolny indeks (włącznie).</param>
    /// <param name="highIndex">Górny indeks (włącznie).</param>
    public void WypiszElementyWZakresie(int lowIndex, int highIndex)
    {
        Console.WriteLine($"\nElementy w zakresie indeksów [{lowIndex} - {highIndex}]:");

        // Określenie realnego zakresu do iteracji
        int startIndex = Math.Max(0, lowIndex);
        int endIndex = Math.Min(Liczby.Length - 1, highIndex);

        // Sprawdzenie, czy faktycznie istnieje jakikolwiek element w tym zakresie
        if (startIndex > endIndex || Liczby.Length == 0)
        {
            Console.WriteLine("[Brak elementów w podanym, prawidłowym zakresie tablicy]");
            return;
        }

        Console.Write("[");
        for (int i = startIndex; i <= endIndex; i++)
        {
            Console.Write(Liczby[i]);
            if (i < endIndex)
            {
                Console.Write(", ");
            }
        }
        Console.WriteLine("]");
    }
}
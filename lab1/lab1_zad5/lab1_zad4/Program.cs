// Program.cs
using AlgorytmySortowania;

// Metoda do pobierania od użytkownika liczby elementów
int PobierzRozmiarTablicy()
{
    int n;
    while (true)
    {
        Console.Write("Podaj ile liczb chcesz posortować (n): ");
        if (int.TryParse(Console.ReadLine(), out n) && n > 0)
        {
            return n;
        }
        Console.WriteLine("Nieprawidłowa wartość. Podaj dodatnią liczbę całkowitą.");
    }
}

// Metoda do pobierania wszystkich liczb od użytkownika
int[] WprowadzLiczby(int n)
{
    int[] tablica = new int[n];
    Console.WriteLine($"\nWprowadź {n} liczb całkowitych:");

    for (int i = 0; i < n; i++)
    {
        Console.Write($"Liczba nr {i + 1}: ");
        if (int.TryParse(Console.ReadLine(), out int liczba))
        {
            tablica[i] = liczba;
        }
        else
        {
            Console.WriteLine("Błąd: Niepoprawny format. Wprowadź poprawną liczbę.");
            i--; // Cofnięcie licznika, aby wprowadzić liczbę ponownie
        }
    }
    return tablica;
}

// Metoda do wyświetlania zawartości tablicy
void WyswietlTablice(string naglowek, int[] tablica)
{
    Console.WriteLine($"\n{naglowek}:");
    Console.WriteLine("[" + string.Join(", ", tablica) + "]");
}


// ******************************************************************
// Główny kod wejścia programu
// ******************************************************************

Console.WriteLine("--- Program Sortujący (Bąbelkowe / Wstawianie) ---");

// 1. Pobranie rozmiaru tablicy (n)
int rozmiar = PobierzRozmiarTablicy();

// 2. Wprowadzenie liczb do tablicy
int[] liczbyDoSortowania = WprowadzLiczby(rozmiar);

// Kopia tablicy (ważne, jeśli chcielibyśmy porównać wyniki obu metod na oryginalnej tablicy)
int[] tablicaKopia = (int[])liczbyDoSortowania.Clone();

// 3. Wybór metody sortowania
Console.WriteLine("\nWybierz metodę sortowania:");
Console.WriteLine("1. Sortowanie bąbelkowe");
Console.WriteLine("2. Sortowanie przez wstawianie");
Console.Write("Wybór (1 lub 2): ");

string wybor = Console.ReadLine();
bool posortowano = false;

if (wybor == "1")
{
    // Wywołanie metody sortującej z pliku Sortowanie.cs
    Sortownik.SortujBabelkowo(tablicaKopia);
    posortowano = true;
    Console.WriteLine("\nWybrano: Sortowanie Bąbelkowe.");
}
else if (wybor == "2")
{
    // Wywołanie metody sortującej z pliku Sortowanie.cs
    Sortownik.SortujWstawianiem(tablicaKopia);
    posortowano = true;
    Console.WriteLine("\nWybrano: Sortowanie przez Wstawianie.");
}
else
{
    Console.WriteLine("Nieprawidłowy wybór. Program zakończy działanie bez sortowania.");
}

// 4. Wyświetlenie wyników
if (posortowano)
{
    WyswietlTablice("Tablica przed sortowaniem", liczbyDoSortowania);
    WyswietlTablice("Tablica po sortowaniu", tablicaKopia);
}

Console.WriteLine("\nKoniec programu. Naciśnij klawisz, aby zamknąć.");
Console.ReadKey();
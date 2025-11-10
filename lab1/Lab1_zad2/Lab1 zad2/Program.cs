using AnalizaDanych; // Importujemy przestrzeń nazw z naszą klasą AnalizatorTablicy

// Definicja stałej dla rozmiaru tablicy
const int ROZMIAR_TABLICY = 10;
// Inicjalizacja tablicy o zadanym rozmiarze
int[] liczby = new int[ROZMIAR_TABLICY];

// ******************************************************************
// 1. Wprowadzanie Danych
// ******************************************************************

Console.WriteLine($"--- Wprowadzanie {ROZMIAR_TABLICY} Liczb ---");

for (int i = 0; i < ROZMIAR_TABLICY; i++)
{
    Console.Write($"Podaj liczbę nr {i + 1}: ");
    string input = Console.ReadLine();

    // Walidacja danych wejściowych: upewnienie się, że użytkownik podał liczbę całkowitą
    if (int.TryParse(input, out int liczba))
    {
        liczby[i] = liczba;
    }
    else
    {
        // Jeśli wprowadzona wartość jest niepoprawna, informujemy użytkownika
        Console.WriteLine("Nieprawidłowy format. Wprowadź poprawną liczbę całkowitą.");
        // Cofnięcie licznika, aby ponownie wprowadzić tę samą liczbę
        i--;
    }
}

Console.WriteLine("\nWprowadzono wszystkie liczby.\n");
Console.WriteLine("*************************************");

// ******************************************************************
// 2. Wywoływanie Metod i Wyświetlanie Wyników
// ******************************************************************

// 1. Obliczanie sumy
long suma = AnalizatorTablicy.ObliczSume(liczby);
Console.WriteLine($"1. Suma elementów tablicy: {suma}");

// 2. Obliczanie iloczynu
long iloczyn = AnalizatorTablicy.ObliczIloczyn(liczby);
Console.WriteLine($"2. Iloczyn elementów tablicy: {iloczyn}");

// 3. Obliczanie średniej
double srednia = AnalizatorTablicy.ObliczSrednia(liczby);
// Używamy formatowania (F2) dla wyświetlenia dwóch miejsc po przecinku
Console.WriteLine($"3. Wartość średnia: {srednia:F2}");

// 4. Wyznaczanie wartości minimalnej
int minimum = AnalizatorTablicy.ZnajdzMinimum(liczby);
Console.WriteLine($"4. Wartość minimalna: {minimum}");

// 5. Wyznaczanie wartości maksymalnej
int maksimum = AnalizatorTablicy.ZnajdzMaksimum(liczby);
Console.WriteLine($"5. Wartość maksymalna: {maksimum}");

Console.WriteLine("*************************************");

// Oczekiwanie na naciśnięcie klawisza przed zamknięciem konsoli
Console.WriteLine("\nNaciśnij dowolny klawisz, aby zakończyć.");
Console.ReadKey();
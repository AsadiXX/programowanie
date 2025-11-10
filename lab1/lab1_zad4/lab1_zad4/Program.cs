// Program.cs

Console.WriteLine("--- Program do Wprowadzania Liczb Całkowitych ---");
Console.WriteLine("Wprowadzaj liczby całkowite. Aby zakończyć, wprowadź liczbę mniejszą od zera (np. -1).\n");

// Używamy konstrukcji 'while(true)' do utworzenia pętli nieskończonej
while (true)
{
    Console.Write("Wprowadź liczbę: ");
    string input = Console.ReadLine();

    // 1. Walidacja: Próbujemy przekonwertować wprowadzony tekst na liczbę całkowitą (int).
    if (int.TryParse(input, out int liczba))
    {
        // 2. Warunek opuszczenia pętli: Sprawdzamy, czy liczba jest mniejsza od zera.
        if (liczba < 0)
        {
            Console.WriteLine($"\nWprowadzono {liczba}. Liczba jest mniejsza od zera. Zakończenie programu...");
            // Używamy instrukcji 'break', aby natychmiast opuścić pętlę nieskończoną.
            break;
        }
        else
        {
            // Jeśli liczba jest >= 0, kontynuujemy działanie pętli
            Console.WriteLine($"Wprowadzona liczba ({liczba}) jest dodatnia lub równa zero. Kontynuuję pętlę.\n");
        }
    }
    else
    {
        // Obsługa błędu, jeśli wprowadzono tekst, a nie liczbę.
        Console.WriteLine("Błąd: Nie wprowadzono poprawnej liczby całkowitej. Spróbuj ponownie.\n");
    }
}

// Ten kod zostanie wykonany dopiero po opuszczeniu pętli za pomocą 'break'.
Console.WriteLine("\nProgram zakończony pomyślnie.");
Console.ReadKey();
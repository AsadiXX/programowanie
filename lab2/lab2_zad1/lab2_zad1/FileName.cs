public class Program
{
    public static void Main()
    {
        // 1. Poprawne utworzenie obiektu
        try
        {
            Osoba pracownik1 = new Osoba("Anna", "Kowalska", 30);
            pracownik1.WyswietlInformacje();

            // Zmiana wieku (poprawna)
            pracownik1.Wiek = 31;
            Console.WriteLine($"Nowy wiek: {pracownik1.Wiek}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Błąd podczas tworzenia/modyfikacji obiektu: {ex.Message}");
        }

        Console.WriteLine();

        // 2. Przykład błędu walidacji (Niepoprawne imię)
        try
        {
            Osoba blednaOsoba = new Osoba("A", "Nowak", 25);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Błąd podczas tworzenia obiektu: {ex.Message}");
        }
    }
}
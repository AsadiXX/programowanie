using System;

public class Licz
{
    // Pole prywatne przechowujące wartość liczbową
    private double value;

    /// <summary>
    /// Konstruktor inicjujący pole 'value' na liczbę przekazaną w parametrze.
    /// </summary>
    /// <param name="poczatkowaWartosc">Początkowa wartość pola.</param>
    public Licz(double poczatkowaWartosc)
    {
        this.value = poczatkowaWartosc;
        Console.WriteLine($"Utworzono nowy obiekt Licz z wartością początkową: {this.value}");
    }

    /// <summary>
    /// Dodaje przekazaną wartość do wartości trzymanej w polu 'value'.
    /// </summary>
    /// <param name="liczba">Wartość do dodania.</param>
    public void Dodaj(double liczba)
    {
        this.value += liczba;
        Console.WriteLine($"Dodano {liczba}. Nowa wartość: {this.value}");
    }

    /// <summary>
    /// Odejmuje przekazaną wartość od wartości trzymanej w polu 'value'.
    /// </summary>
    /// <param name="liczba">Wartość do odjęcia.</param>
    public void Odejmij(double liczba)
    {
        this.value -= liczba;
        Console.WriteLine($"Odjęto {liczba}. Nowa wartość: {this.value}");
    }

    /// <summary>
    /// Wypisuje aktualny stan obiektu (pole 'value').
    /// </summary>
    public void WypiszStan()
    {
        Console.WriteLine($"Aktualna wartość obiektu: {this.value}");
    }
}
using System;

public class Osoba
{
    private string _imie;
    private string _nazwisko;
    private int _wiek;

    /// <summary>
    /// Imię osoby. Musi mieć co najmniej 2 znaki.
    /// </summary>
    public string Imie
    {
        get { return _imie; }
        set
        {
            if (string.IsNullOrEmpty(value) || value.Length < 2)
            {
                throw new ArgumentException("Imię musi mieć co najmniej 2 znaki.");
            }
            _imie = value;
        }
    }

    /// <summary>
    /// Nazwisko osoby. Musi mieć co najmniej 2 znaki.
    /// </summary>
    public string Nazwisko
    {
        get { return _nazwisko; }
        set
        {
            if (string.IsNullOrEmpty(value) || value.Length < 2)
            {
                throw new ArgumentException("Nazwisko musi mieć co najmniej 2 znaki.");
            }
            _nazwisko = value;
        }
    }

    /// <summary>
    /// Wiek osoby. Musi być liczbą dodatnią.
    /// </summary>
    public int Wiek
    {
        get { return _wiek; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("Wiek musi być liczbą dodatnią.");
            }
            _wiek = value;
        }
    }

    /// <summary>
    /// Konstruktor klasy Osoba.
    /// </summary>
    /// <param name="imie">Imię osoby.</param>
    /// <param name="nazwisko">Nazwisko osoby.</param>
    /// <param name="wiek">Wiek osoby.</param>
    public Osoba(string imie, string nazwisko, int wiek)
    {
        // Użycie właściwości w konstruktorze zapewnia, że walidacja zostanie uruchomiona
        Imie = imie;
        Nazwisko = nazwisko;
        Wiek = wiek;
    }

    /// <summary>
    /// Wyświetla informacje o osobie.
    /// </summary>
    public void WyswietlInformacje()
    {
        Console.WriteLine("--- Informacje o Osobie ---");
        Console.WriteLine($"Imię: {Imie}");
        Console.WriteLine($"Nazwisko: {Nazwisko}");
        Console.WriteLine($"Wiek: {Wiek} lat");
        Console.WriteLine("---------------------------");
    }
}
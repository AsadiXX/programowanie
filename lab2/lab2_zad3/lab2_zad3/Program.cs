using System;
using System.Collections.Generic;
using System.Linq; // Niezbędne do użycia metody Average()

public class Student
{
    // Używamy List<int> zamiast stałej tablicy dla elastyczności
    private readonly List<int> _oceny;

    /// <summary>
    /// Imię studenta.
    /// </summary>
    public string Imie { get; set; }

    /// <summary>
    /// Nazwisko studenta.
    /// </summary>
    public string Nazwisko { get; set; }

    /// <summary>
    /// Właściwość obliczeniowa zwracająca średnią arytmetyczną wszystkich ocen.
    /// </summary>
    public double SredniaOcen
    {
        get
        {
            // Sprawdzenie, czy lista ocen nie jest pusta, aby uniknąć dzielenia przez zero
            if (_oceny.Count == 0)
            {
                return 0.0;
            }

            // Używamy metody Average() z LINQ do szybkiego obliczenia średniej
            return _oceny.Average();

            // Ręczne obliczenie (alternatywnie):
            // double suma = 0;
            // foreach (int ocena in _oceny)
            // {
            //     suma += ocena;
            // }
            // return suma / _oceny.Count;
        }
    }

    /// <summary>
    /// Konstruktor inicjujący imię, nazwisko oraz pustą listę ocen.
    /// </summary>
    /// <param name="imie">Imię studenta.</param>
    /// <param name="nazwisko">Nazwisko studenta.</param>
    public Student(string imie, string nazwisko)
    {
        Imie = imie;
        Nazwisko = nazwisko;
        _oceny = new List<int>(); // Inicjalizacja pustej listy ocen
    }

    /// <summary>
    /// Dodaje nową ocenę do listy, sprawdzając, czy jest prawidłowa (np. 1-6).
    /// </summary>
    /// <param name="ocena">Ocena do dodania.</param>
    public void DodajOcene(int ocena)
    {
        // Prosta walidacja (np. oceny szkolne 1-6)
        if (ocena >= 1 && ocena <= 6)
        {
            _oceny.Add(ocena);
            Console.WriteLine($"Dodano ocenę {ocena}.");
        }
        else
        {
            Console.WriteLine($"Błąd: Ocena {ocena} jest nieprawidłowa. Przyjęto zakres 1-6.");
        }
    }

    /// <summary>
    /// Wyświetla pełne informacje o studencie, w tym listę ocen.
    /// </summary>
    public void WyswietlInformacje()
    {
        Console.WriteLine($"\n--- Karta Studenta: {Imie} {Nazwisko} ---");
        Console.WriteLine($"Liczba ocen: {_oceny.Count}");
        Console.WriteLine($"Oceny: {string.Join(", ", _oceny)}");
        Console.WriteLine($"Średnia ocen: {SredniaOcen:N2}"); // :N2 formatuje do 2 miejsc po przecinku
        Console.WriteLine("------------------------------------------");
    }
}
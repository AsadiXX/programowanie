using System;

public class BankAccount
{
    // Pole prywatne do przechowywania salda. Zabezpiecza przed bezpośrednią modyfikacją z zewnątrz.
    private decimal _saldo;

    /// <summary>
    /// Właściwość publiczna, tylko do odczytu.
    /// Zapewnia dostęp do aktualnego salda.
    /// </summary>
    public decimal Saldo
    {
        get { return _saldo; }
        // Brak settera uniemożliwia bezpośrednią modyfikację salda z zewnątrz.
    }

    /// <summary>
    /// Właściwość do przechowywania imienia i nazwiska właściciela konta.
    /// Można ją ustawić w konstruktorze i odczytać.
    /// </summary>
    public string Wlasciciel { get; private set; }

    /// <summary>
    /// Konstruktor inicjalizujący konto.
    /// </summary>
    /// <param name="wlasciciel">Imię i nazwisko właściciela konta.</param>
    /// <param name="poczatkoweSaldo">Początkowa kwota na koncie.</param>
    public BankAccount(string wlasciciel, decimal poczatkoweSaldo = 0)
    {
        if (string.IsNullOrWhiteSpace(wlasciciel))
        {
            throw new ArgumentException("Właściciel konta nie może być pusty.");
        }
        if (poczatkoweSaldo < 0)
        {
            throw new ArgumentException("Początkowe saldo nie może być ujemne.");
        }

        // Używamy prywatnego settera dla Wlasciciel i pola dla _saldo
        Wlasciciel = wlasciciel;
        _saldo = poczatkoweSaldo;
        Console.WriteLine($"Konto dla {Wlasciciel} zostało utworzone z saldem: {Saldo:C}.");
    }

    /// <summary>
    /// Metoda do wpłacania środków na konto.
    /// </summary>
    /// <param name="kwota">Kwota do wpłacenia.</param>
    /// <returns>True, jeśli wpłata się powiodła.</returns>
    public bool Wplata(decimal kwota)
    {
        if (kwota <= 0)
        {
            Console.WriteLine("Błąd: Kwota wpłaty musi być dodatnia.");
            return false;
        }

        _saldo += kwota; // Zwiększenie salda poprzez modyfikację prywatnego pola.
        Console.WriteLine($"Wpłacono {kwota:C}. Nowe saldo: {Saldo:C}");
        return true;
    }

    /// <summary>
    /// Metoda do wypłacania środków z konta.
    /// </summary>
    /// <param name="kwota">Kwota do wypłacenia.</param>
    /// <returns>True, jeśli wypłata się powiodła.</returns>
    public bool Wyplata(decimal kwota)
    {
        if (kwota <= 0)
        {
            Console.WriteLine("Błąd: Kwota wypłaty musi być dodatnia.");
            return false;
        }

        // Walidacja: Sprawdzenie, czy jest wystarczająca ilość środków
        if (_saldo >= kwota)
        {
            _saldo -= kwota; // Zmniejszenie salda poprzez modyfikację prywatnego pola.
            Console.WriteLine($"Wypłacono {kwota:C}. Nowe saldo: {Saldo:C}");
            return true;
        }
        else
        {
            Console.WriteLine($"Błąd: Niewystarczające środki. Saldo: {Saldo:C}, Wymagane: {kwota:C}");
            return false;
        }
    }
}
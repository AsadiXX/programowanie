using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Program
{
    public static void Main()
    {
        // 1. Utworzenie nowego studenta
        Student student1 = new Student("Marta", "Zielińska");
        student1.WyswietlInformacje(); // Średnia powinna być 0.00

        // 2. Dodawanie ocen
        student1.DodajOcene(5);
        student1.DodajOcene(4);
        student1.DodajOcene(5);
        student1.DodajOcene(6);
        student1.DodajOcene(3);

        // 3. Próba dodania nieprawidłowej oceny
        student1.DodajOcene(10);

        // 4. Wyświetlenie zaktualizowanych informacji i średniej
        student1.WyswietlInformacje();

        // Bezpośredni dostęp do obliczonej właściwości
        Console.WriteLine($"Średnia studentki {student1.Nazwisko} to: {student1.SredniaOcen:N2}");
    }
}
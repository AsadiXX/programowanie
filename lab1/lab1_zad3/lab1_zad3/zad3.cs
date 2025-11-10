// Program.cs

namespace PetlaZWykluczeniami
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Wyświetlanie liczb od 20 do 0 (z wykluczeniem 2, 6, 9, 15, 19) ---");

            // Ustawienie tablicy z liczbami, które mają zostać pominięte
            int[] wykluczoneLiczby = { 2, 6, 9, 15, 19 };

            // Pętla iterująca od 20 (włącznie) do 0 (włącznie). Licznik 'i' maleje w każdej iteracji.
            for (int i = 20; i >= 0; i--)
            {
                // Sprawdzenie, czy bieżąca liczba 'i' znajduje się w tablicy wykluczonych.
                // Używamy metody Contains, która sprawdza obecność elementu w kolekcji.
                if (wykluczoneLiczby.Contains(i))
                {
                    // Instrukcja 'continue' natychmiast przerywa bieżącą iterację pętli
                    // i przechodzi do następnej (czyli do i-- w tym przypadku), 
                    // pomijając cały kod znajdujący się poniżej.
                    Console.WriteLine($"Pominięto: {i}");
                    continue;
                }

                // Ten kod zostanie wykonany tylko wtedy, gdy 'continue' nie zostanie wywołane.
                Console.WriteLine($"Liczba: {i}");
            }

            Console.WriteLine("\nZakończono wyświetlanie.");
            Console.ReadKey();
        }
    }
}
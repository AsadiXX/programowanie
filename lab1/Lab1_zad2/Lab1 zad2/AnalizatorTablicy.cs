namespace AnalizaDanych
{
    // Klasa przechowująca wszystkie algorytmy do analizy tablicy liczb.
    public static class AnalizatorTablicy
    {
        /// <summary>
        /// Oblicza sumę wszystkich elementów w tablicy liczb całkowitych.
        /// </summary>
        /// <param name="liczby">Tablica do przeanalizowania.</param>
        /// <returns>Suma elementów.</returns>
        public static long ObliczSume(int[] liczby)
        {
            // long jest używany na wypadek, gdyby suma przekroczyła zakres int.
            long suma = 0;
            // Iteracja przez każdy element tablicy
            foreach (int liczba in liczby)
            {
                suma += liczba;
            }
            return suma;
        }

        /// <summary>
        /// Oblicza iloczyn wszystkich elementów w tablicy liczb całkowitych.
        /// </summary>
        /// <param name="liczby">Tablica do przeanalizowania.</param>
        /// <returns>Iloczyn elementów. Zwraca 0, jeśli tablica zawiera 0.</returns>
        public static long ObliczIloczyn(int[] liczby)
        {
            // long jest używany na wypadek, gdyby iloczyn szybko przekroczył zakres int.
            // Inicjalizacja iloczynu na 1.
            long iloczyn = 1;

            foreach (int liczba in liczby)
            {
                // Jeśli jakakolwiek liczba wynosi 0, iloczyn jest natychmiast 0.
                if (liczba == 0)
                    return 0;

                iloczyn *= liczba;
            }
            return iloczyn;
        }

        /// <summary>
        /// Wyznacza średnią arytmetyczną elementów tablicy.
        /// </summary>
        /// <param name="liczby">Tablica do przeanalizowania.</param>
        /// <returns>Wartość średnia jako liczba zmiennoprzecinkowa (double).</returns>
        public static double ObliczSrednia(int[] liczby)
        {
            // Sprawdzenie, czy tablica nie jest pusta, aby uniknąć dzielenia przez zero.
            if (liczby == null || liczby.Length == 0)
            {
                return 0.0;
            }

            // Używamy metody ObliczSume, aby uzyskać sumę.
            long suma = ObliczSume(liczby);

            // Dzielenie sumy przez liczbę elementów.
            // (double) przed sumą zapewnia, że wynik będzie zmiennoprzecinkowy.
            return (double)suma / liczby.Length;
        }

        /// <summary>
        /// Wyznacza najmniejszą wartość w tablicy.
        /// </summary>
        /// <param name="liczby">Tablica do przeanalizowania.</param>
        /// <returns>Wartość minimalna. Zwraca 0, jeśli tablica jest pusta.</returns>
        public static int ZnajdzMinimum(int[] liczby)
        {
            if (liczby == null || liczby.Length == 0)
            {
                return 0;
            }

            // Inicjalizacja minimum pierwszym elementem tablicy
            int minimum = liczby[0];

            // Pętla zaczyna od drugiego elementu (indeks 1)
            for (int i = 1; i < liczby.Length; i++)
            {
                // Sprawdzenie, czy bieżący element jest mniejszy niż dotychczasowe minimum
                if (liczby[i] < minimum)
                {
                    minimum = liczby[i];
                }
            }
            return minimum;
        }

        /// <summary>
        /// Wyznacza największą wartość w tablicy.
        /// </summary>
        /// <param name="liczby">Tablica do przeanalizowania.</param>
        /// <returns>Wartość maksymalna. Zwraca 0, jeśli tablica jest pusta.</returns>
        public static int ZnajdzMaksimum(int[] liczby)
        {
            if (liczby == null || liczby.Length == 0)
            {
                return 0;
            }

            // Inicjalizacja maksimum pierwszym elementem tablicy
            int maksimum = liczby[0];

            // Pętla iterująca po wszystkich elementach
            foreach (int liczba in liczby)
            {
                // Sprawdzenie, czy bieżący element jest większy niż dotychczasowe maksimum
                if (liczba > maksimum)
                {
                    maksimum = liczba;
                }
            }
            return maksimum;
        }
    }
}
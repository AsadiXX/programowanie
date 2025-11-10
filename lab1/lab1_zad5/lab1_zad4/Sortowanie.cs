namespace AlgorytmySortowania
{
    // Klasa statyczna zawierająca algorytmy sortowania.
    public static class Sortownik
    {
        /// <summary>
        /// Sortuje tablicę metodą bąbelkową (Bubble Sort).
        /// </summary>
        /// <param name="tablica">Tablica liczb do posortowania.</param>
        public static void SortujBabelkowo(int[] tablica)
        {
            int n = tablica.Length;
            // Zewnętrzna pętla: iteruje przez cały proces sortowania.
            for (int i = 0; i < n - 1; i++)
            {
                // Wewnętrzna pętla: przesuwa największy nieposortowany element na koniec.
                for (int j = 0; j < n - i - 1; j++)
                {
                    // Porównanie sąsiednich elementów
                    if (tablica[j] > tablica[j + 1])
                    {
                        // Zamiana miejsc: jeśli element j jest większy niż j+1
                        int temp = tablica[j];
                        tablica[j] = tablica[j + 1];
                        tablica[j + 1] = temp;
                    }
                }
            }
        }

        /// <summary>
        /// Sortuje tablicę metodą wstawiania (Insertion Sort).
        /// </summary>
        /// <param name="tablica">Tablica liczb do posortowania.</param>
        public static void SortujWstawianiem(int[] tablica)
        {
            int n = tablica.Length;
            // Pętla iteruje od drugiego elementu (indeks 1) do końca.
            for (int i = 1; i < n; ++i)
            {
                // Wartość do wstawienia (klucz)
                int klucz = tablica[i];
                int j = i - 1;

                // Przesuwanie elementów większych od klucza w prawo.
                while (j >= 0 && tablica[j] > klucz)
                {
                    tablica[j + 1] = tablica[j];
                    j = j - 1;
                }
                // Wstawienie klucza w odpowiednie miejsce.
                tablica[j + 1] = klucz;
            }
        }
    }
}
using System;
using System.Collections;
using System.Collections.Generic;

class Program
{
    static List<int> SitoEratostenesa(int n)
    {
        bool[] liczby = new bool[n];
        for (int i = 1; i < n; i++) 
            liczby[i] = true;

        liczby[1] = false; 

        int i1 = 2;
        while (i1 < n)
        {
            if (liczby[i1])
            {
                int j = i1 * 2;
                while (j < n)
                {
                    liczby[j] = false;
                    j += i1;
                }
            }
            i1 += 1;
        }

        List<int> pierwsze = new List<int>();
        for (int k = 1; k < n; k++) 
        {
            if (liczby[k])
                pierwsze.Add(k);
        }
        return pierwsze;
    }
    /*******************************************************
    nazwa funkcji: SitoEratostenesa
    parametry wejściowe: int n – zakres, do którego szukane są liczby pierwsze(nienależący do zbioru)
    wartość zwracana: List<int> – lista wszystkich liczb pierwszych mniejszych od n
    informacje: Funkcja implementuje algorytm Sita Eratostenesa.
              Tworzy tablicę boolowską, która oznacza liczby pierwsze.
              Eliminując wielokrotności każdej kolejnej liczby pierwszej,
              generuje listę wszystkich liczb pierwszych<n.
    autor: Kamil Szat
    *******************************************************/

    static void Main()
    {
        var wynik = SitoEratostenesa(100);
        Console.WriteLine(string.Join(", ", wynik));
    }
    /*******************************************************
     nazwa funkcji: Main
     parametry wejściowe: brak
     wartość zwracana: void
     informacje: Funkcja główna programu. Wywołuje funkcję SitoEratostenesa z argumentem 100
                  i wypisuje wynik (liczby pierwsze mniejsze niż 100) w konsoli.
     autor: Kamil Szat
    *******************************************************/
}


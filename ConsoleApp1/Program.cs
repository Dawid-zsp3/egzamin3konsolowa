using System;

class Program
{
    static void Main()
    {
        int[] Ksiazki = new int[5];

        Console.WriteLine("Podaj numery 5 książek do posortowanie: ");

        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine("Podaj numer książki" + (i + 1)+ ":");
            string line = Console.ReadLine();
            if(!int.TryParse(line, out int liczba))
            {
                Console.WriteLine("To nie jest liczba");
                i--;
                continue;
            }
            /****************
             * opis: funkcja ma na celu pobranie od uzytkownika liczb oraz stwierdzenie czy sa liczba
             * pola: < Console.WriteLine("Podaj numer książki" + (i + 1)+ ":");
             * string line = Console.ReadLine();> pobiera liczbe od uzytkownika
             * < Console.WriteLine("To nie jest liczba");
                i--;
                continue;> jesli wszystko sie zgadza kontynuuje program
             * 
             ****************/
            if (liczba < 1 || liczba > 10)
            {
                Console.WriteLine("Ksiązka jest poza przedzialem");
                i--;
            }
            else
            {
                Ksiazki[i] = liczba;
            }
            /****************
             * opis:funkcja majaca na celu sprawdzenie czy ksiazka nie jest poza przedzialem
             * <if> sprawdza warunek
             * *****************/
        }
        SortujRosnaco(Ksiazki);
        Console.WriteLine("Lista książek");
        for(int i = 0; i < 5; i++)
        {
            Console.WriteLine("-" + Ksiazki[i]);
        }
    }
    static void SortujRosnaco(int[] t)
    {
        for(int i = 0; i < t.Length - 1; i++)
        {
            for (int j = 0; j < t.Length - 1; j++)
            {
                if (t[j] > t[j + 1])
                {
                    int temp = t[j];
                    t[j] = t[j + 1];
                    t[j + 1] = temp;
                }
            }
        }
    }
    /***************
     * opis: Tu znajduje sie sortowanie babelkowe majace na celu posortowanie liczb zgodnie z zalozeniem programu
     * <static void SortujRosnaco> przechowuje cala funkcje sortownaia
     * 
     ***************/

}
using System;
namespace egzamin
{
    internal class Program
    {
        static int n;
        static bool[] t;

    static void Wykreslaj(bool[] tab,int n)
        {
            int granica=(int)Math.Round(Math.Sqrt(n));
            int j;
            for (int i = 2; i < granica; i++)
            {
                if (tab[i] = true)
                    for (j = 2 * i; j < n; j += i)
                        tab[j] = false;
            }
        }
        static void wypiszPierwsze(bool[] tab, int n)
        {
            Console.WriteLine("Liczby pierwsze to: ");
            int i = 2;
            do
            {
                if (tab[i] == true) Console.Write(string.Format("{0}, ", i));
                i++;
            } while (i < n);
        }
        static void Main(string[] args)
        {
            Console.Write("Podaj rozmiar tablicy n = ");
                n=int.Parse(Console.ReadLine());
            t= new bool[n];
            for(int i = 0; i < n; i++) t[i]=true;
            Wykreslaj(t,n);
            wypiszPierwsze(t,n);
            Console.ReadKey();
        }
}    }
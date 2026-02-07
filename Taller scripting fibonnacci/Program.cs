using System;

class Program
{
    static bool EsPrimo(long x)
    {
        if (x < 2) return false;
        if (x == 2) return true;
        if (x % 2 == 0) return false;

        long limite = (long)Math.Sqrt(x);
        for (long i = 3; i <= limite; i += 2)
        {
            if (x % i == 0) return false;
        }
        return true;
    }

    static void ImprimirPrimosFibonacci(int n)
    {
        long a = 0;
        long b = 1;

        for (int i = 0; i < n; i++)
        {
            long termino = a;

            if (EsPrimo(termino))
                Console.WriteLine(termino);

            long siguiente = a + b;
            a = b;
            b = siguiente;
        }
    }

    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        ImprimirPrimosFibonacci(n);
    }
}

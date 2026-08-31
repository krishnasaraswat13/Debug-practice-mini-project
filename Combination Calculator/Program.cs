using System;

class Program
{
    static void Main(string[] args)
    {
        int n, r, result;

        Console.Write("Enter n: ");
        n = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter r: ");
        r = Convert.ToInt32(Console.ReadLine());

        result = nCr(n, r);

        Console.WriteLine("Combination is: " + result);
    }

    static int nCr(int n, int r)
    {
        int x, y, z, ans;

        x = factorial(n);
        y = factorial(r);
        z = factorial(n - r);

        ans = x / (y * z); 

        return ans;
    }

    static int factorial(int num)
    {
        int fact = 1;
         
        for (int i = 1; i <= num; i++)
        {
            fact = fact * i;
        }

        return fact;
    }
}

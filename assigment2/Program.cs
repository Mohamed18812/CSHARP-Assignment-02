using System;

class Program
{
    static void Main()
    {

        // Q1
        double d = 9.99;
        int x1 = (int)d;
        Console.WriteLine(x1);

        // Q2
        int n = 5;
        double d2 = n / 2.0;
        Console.WriteLine(d2);

        // Q3
        int age = int.Parse(Console.ReadLine());

        // Q4
        string s4 = "12a";
        try
        {
            Console.WriteLine(int.Parse(s4));
        }
        catch
        {
        }

        // Q5
        string s5 = "12a";
        int x5;
        if (int.TryParse(s5, out x5))
            Console.WriteLine(x5);
        else
            Console.WriteLine("Invalid");

        // Q6
        object o6 = 10;
        int a6 = (int)o6;
        Console.WriteLine(a6 + 1);

        // Q7
        object o7 = 10;
        try
        {
            long x7 = (long)o7;
            Console.WriteLine(x7);
        }
        catch
        {
            Console.WriteLine("Error");
        }

        // Q8
        object o8 = 10;
        long x8;
        if (o8 is int)
            x8 = (int)o8;
        else
            x8 = -1;
        Console.WriteLine(x8);

        // Q9
        string? name9 = null;
        Console.WriteLine(name9?.Length);

        // Q10
        string? name10 = null;
        Console.WriteLine(name10?.Length ?? 0);

        // Q11
        string? s11 = null;
        int x11;
        if (!int.TryParse(s11, out x11))
            x11 = 0;
        Console.WriteLine(x11);

        // Q12
        string? s12 = null;
        if (s12 != null)
            Console.WriteLine(s12.Length);

        // Q13
        string? s13 = null;
        Console.WriteLine(Convert.ToInt32(s13));

        // Q14
        string? s14 = null;
        try
        {
            int a14 = int.Parse(s14);
        }
        catch
        {
        }
        Console.WriteLine(Convert.ToInt32(s14));

        // Q15
        string? user = null;
        Console.WriteLine(user?.ToUpper() ?? "Guest");

    }
}
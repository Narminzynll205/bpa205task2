using System;

namespace firsttask205Revanmlm
{
    
    internal class Program
        {
            static void Swap(ref int a, ref int b)
            {
                a = a + b; //a=5 b=10 ; a=15 b=8
                b = a - b; //a=13 b=8
                a = a - b; //a=13 b=8
            }
            static void Main(string[] args)
            {
                Console.Write("Enter a: ");
                int a = int.Parse(Console.ReadLine());
                Console.Write("Enter b: ");
                int b = int.Parse(Console.ReadLine());
                Console.WriteLine($"Before swap: a={a},b={b}");
                Swap(ref a, ref b);
                Console.WriteLine($"After swap: a={a},b={b}");
            }

        static void Calculate(double radius, out double area, out double circumference)
        {
            area = Math.PI * radius * radius;
            circumference = 2 * Math.PI * radius;
        }
        static void Accept(ref double number)
        {
            number = number * 110 / 100;
        }
        static void Reverse(int number, out int result)
        {
            result = 0;
            while (number > 0)
            {
                int a = number % 10;
                result = result * 10 + a;
                number = number / 10;
            }
        }

        static void Concat(ref string maint, params string[] elaveler)
        {
            foreach (string item in elaveler)
            {
                maint += item;
            }
        }
    }
    }




    //internal class Program
    //{
    //    static void Calculate(double radius, out double area, out double circumference)
    //    {
    //        area = Math.PI * radius * radius;
    //        circumference = 2 * Math.PI * radius;
    //    }
    //    static void Main(string[] args)
    //    {
    //        Console.Write("Enter the radius of the circle: ");
    //        double radius = double.Parse(Console.ReadLine());
    //        Calculate(radius, out double area, out double circumference);
    //        Console.WriteLine($"Area: {area}");
    //        Console.WriteLine($"Circumference: {circumference}");
    //    }
    //}


    //internal class Program
    //{
    //    static void Accept(ref double number)
    //    {
    //        number = number * 110 / 100;
    //    }
    //    static void Main(string[] args)
    //    {
    //        Console.Write("Enter a number: ");
    //        double number = double.Parse(Console.ReadLine());
    //        Console.WriteLine($"Before: {number}");
    //        Accept(ref number);
    //        Console.WriteLine($"After: {number}");
    //    }
    //}


    //internal class Program
    //{
    //    static void Reverse(int number, out int result)
    //    {
    //        result = 0;
    //        while (number > 0)
    //        {
    //            int a = number % 10;
    //            result = result * 10 + a;
    //            number = number / 10;
    //        }
    //    }
    //    static void Main(string[] args)
    //    {
    //        Console.Write("Enter number: ");
    //        int number = int.Parse(Console.ReadLine());
    //        int result;
    //        Reverse(number, out result);
    //        Console.WriteLine($"Reversed number: {result}");
    //    }
    //}


    //internal class Program
    //{
    //    static void Concat(ref string maint, params string[] elaveler)
    //    {
    //        foreach (string item in elaveler)
    //        {
    //            maint += item;
    //        }
    //    }
    //    static void Main(string[] args)
    //    {
    //        Console.Write("Enter your text: ");
    //        string maint = Console.ReadLine();
    //        Console.Write("word do you wand to add:");
    //        int count = int.Parse(Console.ReadLine());
    //        string[] elave = new string[count];
    //        for (int i = 0; i < count; i++)
    //        {
    //            Console.Write("Added: ");
    //            elave[i] = Console.ReadLine()!;

    //        }
    //        Concat(ref maint, elave);
    //        Console.WriteLine(maint);

    //    }
    //}











using System;

public class AddAttributes
{
    public int Add(int a, int b)
    {
        return a + b;
    }

    public double Add(double a, double b)
    {
        return a + b;
    }

    public decimal Add(decimal a, decimal b, decimal c)
    {
        return a + b + c;
    }

    public string Add(string a, string b)
    {
        return a + b;
    }

    public string Add(int number, string text)
    {
        return number + text;
    }

    public string Add(string text, int number)
    {
        return text + number;
    }

    public void RunAll()
    {
        System.Console.WriteLine(Add(5, 7));
        System.Console.WriteLine(Add(5, 7.5));
        System.Console.WriteLine(Add(5.1m, 2.1m, 6.1m));
        System.Console.WriteLine(Add("Sa", "lom"));
        System.Console.WriteLine(Add(10, " ta inson"));
    }
}
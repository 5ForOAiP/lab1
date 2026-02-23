using System;
class Program
{
    static void Main()
    {
        Person a = new Person();
        a.Read();
        a.Display();
    }
}
public class Person
{
    public double first;
    public double second;
    public void Read()
    {
        Console.Write("Введите число:");
        first = Convert.ToDouble(Console.ReadLine());
        Console.Write("Введите степень:");
        second = Convert.ToDouble(Console.ReadLine());
    }
    public void Display()
    {
        double result = power();
     Console.WriteLine($"{first} в степени {second} = {result}");
    }

    public double power()
    {
        return Math.Pow(first, second);
    }
}
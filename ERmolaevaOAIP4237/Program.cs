using System;

class Program
{
    static void Main()
    {
        Goods product = new Goods();
        product.Read();
        Console.WriteLine("Введенные данные");
        product.Display();

        Console.Write("Введите новую цену: ");
        double newPrice = Convert.ToDouble(Console.ReadLine());
        product.ChangePrice(newPrice);

        Console.Write("На сколько уменьшилось количество: ");
        int Decrease = Convert.ToInt32(Console.ReadLine());
        product.DecreaseQuantity(Decrease);

        Console.WriteLine("Результат");
        product.Display();
        Console.WriteLine(product.GetCostString());

        Console.WriteLine("Нажмите Enter для выхода...");
        Console.ReadLine();
    }
}
public class Goods
{
    public string name;
    public DateTime date;
    public double price;
    public int quantity;
    public string invoiceNumber;
public Goods()
{
        name = "Неизвестный товар";
        date = DateTime.Now;
        price = 0.0;
        quantity = 0;
        invoiceNumber = "000000";
}

    public Goods(string name, double price, int quantity)
{
    this.name = name;
    this.price = price;
    this.quantity = quantity;
    date = DateTime.Now;
    invoiceNumber = "000000";
}
public void ChangePrice (double NewPrice)
{
    price=NewPrice;
}
public void IncreaseQuantity(int amount)
{
    quantity += amount;
}
public void DecreaseQuantity(int amount)
{
    quantity -= amount;
}
public double CalculateCost()
{
    return price * quantity;
}
public string GetCostString()
{
    return $"Стоимость товара '{name}': {CalculateCost()} руб.";
}
    public void Read()
{
    Console.Write("Название товара: ");
    name = Console.ReadLine();
    Console.Write("Цена: ");
    price = Convert.ToDouble(Console.ReadLine());
    Console.Write("Количество: ");
    quantity = Convert.ToInt32(Console.ReadLine());
    Console.Write("Номер накладной: ");
    invoiceNumber = Console.ReadLine();
    date = DateTime.Now;
}
public void Display()
{
    Console.WriteLine("Название: " + name);
    Console.WriteLine("Цена: " + price + " руб.");
    Console.WriteLine("Количество: " + quantity);
    Console.WriteLine("Дата: " + date.ToShortDateString());
    Console.WriteLine("Номер накладной: " + invoiceNumber);
    Console.WriteLine("Общая стоимость: " + CalculateCost() + " руб.");
}
}
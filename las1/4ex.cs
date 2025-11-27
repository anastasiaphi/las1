using System;

// Interface Segregation Principle
interface IDiscount
{
    void ApplyDiscount(String discount);
    void ApplyPromocode(String promocode);
}

interface IColor
{
    void SetColor(byte color);
    
}
interface ISize
{
    void SetSize(byte size);
}
interface IPrice
{
       void SetPrice(double price);
}


class Book : IDiscount, IPrice
{
    private double price;
    public void SetPrice(double price)
    {
        this.price = price;
    }
    public void ApplyDiscount(string discount)
    {
        Console.WriteLine($"Discount '{discount}' applied to the book.");
    }

    public void ApplyPromocode(string promocode)
    {
        Console.WriteLine($"Promocode '{promocode}' applied to the book.");
    }
}
class Sweater : IDiscount, IPrice, ISize, IColor
{
    private double price;
    private byte color;
    private byte size;
    public void SetPrice(double price)
    {
        this.price = price;
    }
    public void ApplyDiscount(string discount)
    {
        Console.WriteLine($"Discount '{discount}' applied to the sweater.");
    }

    public void ApplyPromocode(string promocode)
    {
        Console.WriteLine($"Promocode '{promocode}' applied to the sweater.");
    }
    public void SetSize(byte size)
    {
        this.size = size;
    }
    public void SetColor(byte color)
    {
        this.color = color;
    }

}

    class Program
{
    static void Main(string[] args)
    {
        Book book = new Book();
        book.SetPrice(200);
        book.ApplyDiscount("15%");
        book.ApplyPromocode("SAVE10");

        Sweater sweater = new Sweater();
        sweater.SetPrice(1000);
        sweater.SetSize(42);
        sweater.SetColor(3);
        sweater.ApplyDiscount("20%");
        Console.ReadKey();
    }
}


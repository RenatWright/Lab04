using System;
using System.Collections.Generic;

interface IDisplayable
{
    void Display();
}

interface IPriceComparable
{
    double Price { get; }
}

abstract class Publication : IDisplayable, IPriceComparable
{
    public string Title { get; protected set; }
    public double Price { get; protected set; }

    public Publication(string title)
    {
        Title = title;
    }

    public abstract void Display();
}

class Child1 : Publication, IComparable<Child1>
{
    public string PaperQuality { get; private set; }

    public Child1(string title, string paperQuality, double basePrice) : base(title)
    {
        PaperQuality = paperQuality;
        Price = CalculatePrice(basePrice);
    }

    private double CalculatePrice(double basePrice)
    {
        return PaperQuality.ToLower() switch
        {
            "висока" => basePrice * 2.0,
            "середня" => basePrice * 1.5,
            "низька" => basePrice * 1.0,
            _ => basePrice
        };
    }

    public override void Display()
    {
        Console.WriteLine($"журнал папiр={PaperQuality}   цiна={Price:0.00}");
    }

    public int CompareTo(Child1 other)
    {
        return Price.CompareTo(other.Price);
    }
}

class Child2 : Publication, IComparable<Child2>
{
    public string CoverType { get; private set; }
    public int PageCount { get; private set; }

    public Child2(string title, string coverType, int pageCount, double basePrice) : base(title)
    {
        CoverType = coverType;
        PageCount = pageCount;
        Price = CalculatePrice(basePrice);
    }

    private double CalculatePrice(double basePrice)
    {
        double price = basePrice;

        price *= CoverType.ToLower() switch
        {
            "тверда" => 1.6,
            "м'яка" => 1.0,
            _ => 1.0
        };

        if (PageCount > 100)
            price *= 1.3;
        else if (PageCount > 50)
            price *= 1.1;

        return Math.Round(price, 2);
    }

    public override void Display()
    {
        Console.WriteLine($"книга обкладинка={CoverType} сторiнок={PageCount}   цiна={Price:0.00}");
    }

    public int CompareTo(Child2 other)
    {
        return PageCount.CompareTo(other.PageCount);
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("---журнал---");
        Child1[] magazines = new Child1[3];

        magazines[0] = new Child1("Журнал", "низька", 100.0);
        magazines[1] = new Child1("Журнал", "висока", 100.0);
        magazines[2] = new Child1("Журнал", "низька", 100.0);

        foreach (var magazine in magazines)
        {
            magazine.Display();
        }

        Array.Sort(magazines);

        Console.WriteLine("---сортування за цiною---");
        foreach (var magazine in magazines)
        {
            magazine.Display();
        }

        Console.WriteLine("---книга---");
        Child2[] books = new Child2[3];

        books[0] = new Child2("Книга", "тверда", 52, 15.875);
        books[1] = new Child2("Книга", "м'яка", 74, 15.0);
        books[2] = new Child2("Книга", "м'яка", 54, 15.0);

        foreach (var book in books)
        {
            book.Display();
        }

        Array.Sort(books);

        Console.WriteLine("---сортування за кiлькiстю сторiнок---");
        foreach (var book in books)
        {
            book.Display();
        }

        Console.WriteLine("\nНатиснiть будь-яку клавiшу для виходу...");
        Console.ReadKey();
    }
}
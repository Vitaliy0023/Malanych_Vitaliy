using System;
using System.Text;


interface IInfo
{
    void ShowInfo();
}

// Абстрактний клас
abstract class Vehicle : IComparable, ICloneable, IInfo
{
    public int Price { get; set; }
    public int Speed { get; set; }
    public int Year { get; set; }

    public virtual void ShowInfo()
    {
        Console.WriteLine($"Ціна: {Price}$");
        Console.WriteLine($"Швидкість: {Speed} км/год");
        Console.WriteLine($"Рік випуску: {Year}");
    }

    // Сортування по швидкості
    public int CompareTo(object obj)
    {
        Vehicle other = obj as Vehicle;

        if (other != null)
            return this.Speed.CompareTo(other.Speed);

        throw new Exception("Помилка порівняння");
    }

    // Клонування
    public object Clone()
    {
        return this.MemberwiseClone();
    }
}

// Літак
class Plane : Vehicle
{
    public int Height { get; set; }
    public int Passengers { get; set; }

    public override void ShowInfo()
    {
        Console.WriteLine("\nЛітак:");
        base.ShowInfo();
        Console.WriteLine($"Висота: {Height} м");
        Console.WriteLine($"Пасажири: {Passengers}");
    }
}

// Автомобіль
class Car : Vehicle
{
    public override void ShowInfo()
    {
        Console.WriteLine("\nАвтомобіль:");
        base.ShowInfo();
    }
}

// Корабель
class Ship : Vehicle
{
    public int Passengers { get; set; }
    public string Port { get; set; }

    public override void ShowInfo()
    {
        Console.WriteLine("\nКорабель:");
        base.ShowInfo();
        Console.WriteLine($"Пасажири: {Passengers}");
        Console.WriteLine($"Порт: {Port}");
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Vehicle[] vehicles =
        {
            new Plane()
            {
                Price = 5000000,
                Speed = 900,
                Year = 2015,
                Height = 10000,
                Passengers = 180
            },

            new Car()
            {
                Price = 25000,
                Speed = 220,
                Year = 2022
            },

            new Ship()
            {
                Price = 2000000,
                Speed = 60,
                Year = 2010,
                Passengers = 500,
                Port = "Одеса"
            }
        };

        Console.WriteLine("Масив до сортування:");

        foreach (Vehicle v in vehicles)
            v.ShowInfo();

        Array.Sort(vehicles);

        Console.WriteLine("\nМасив після сортування:");

        foreach (Vehicle v in vehicles)
            v.ShowInfo();

        Console.WriteLine("\nКлонування об'єкта:");

        Vehicle copy = (Vehicle)vehicles[0].Clone();
        copy.ShowInfo();
    }
}
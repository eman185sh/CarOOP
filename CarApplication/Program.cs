using System;

class Car
{
    private string brand;
    private string model;
    private int year;

    public string Brand
    {
        get { return brand; }
        set { brand = value; }
    }

    public string Model
    {
        get { return model; }
        set { model = value; }
    }

    public int Year
    {
        get { return year; }
        set { year = value; }
    }

    public void Start()
    {
        Console.WriteLine("The car is starting");
    }

    public void Drive()
    {
        Console.WriteLine("The car is driving");
    }

    public void Stop()
    {
        Console.WriteLine("The car has stopped");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Car car1 = new Car();
        Car car2 = new Car();

        car1.Brand = "Toyota";
        car1.Model = "Corolla";
        car1.Year = 2020;

        car2.Brand = "BMW";
        car2.Model = "X5";
        car2.Year = 2022;

        Console.WriteLine("Car 1 Info:");
        Console.WriteLine(car1.Brand);
        Console.WriteLine(car1.Model);
        Console.WriteLine(car1.Year);
        car1.Start();
        car1.Drive();
        car1.Stop();

        Console.WriteLine();

        Console.WriteLine("Car 2 Info:");
        Console.WriteLine(car2.Brand);
        Console.WriteLine(car2.Model);
        Console.WriteLine(car2.Year);
        car2.Start();
        car2.Drive();
        car2.Stop();
    }
}

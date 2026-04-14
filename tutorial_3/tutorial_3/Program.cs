using System;

public class Car
{
    // attributes
    public string Make;
    public string Model;

    // constructor
    public Car(string make, string model)
    {
        Make = make;
        Model = model;
    }
}

class Program
{
    static void Main(string[] args)
    {
        // create object
        Car car1 = new Car("Honda", "BMW");

        // print values
        Console.WriteLine("Car Make: " + car1.Make);
        Console.WriteLine("Model: " + car1.Model);

    }
}
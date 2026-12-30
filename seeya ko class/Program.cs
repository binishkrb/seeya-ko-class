using System.ComponentModel.DataAnnotations;

class Program
{
    static void Main()
    {
        // Default constructor
        Car c1 = new Car();
        Console.WriteLine("Car 1: " + c1.Type + " " + c1.Color);
        // Parametrized constructor
        Console.WriteLine("Please enter the car type and color : ");
        string type = Console.ReadLine();
        string color = Console.ReadLine();

        Car c2 = new Car(type, color);
        Console.WriteLine("Car 2: " + c2.Type + " " + c2.Color);
    }
}
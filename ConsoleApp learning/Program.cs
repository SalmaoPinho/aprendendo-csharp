// See https://aka.ms/new-console-template for more information

// DEMONSTRATION - Top-level statements MUST come first, before any types
Console.WriteLine("=== C# INTERFACE BASICS ===\n");

// Using interface as type
IAnimal dog = new Dog("Buddy", 3);
dog.MakeSound();
dog.Eat("kibble");
Console.WriteLine($"Age: {dog.Age}\n");

// Multiple interfaces
Duck duck = new Duck("Donald", 2);
duck.MakeSound();
((IWalkable)duck).Walk();
((ISwimmable)duck).Swim();
Console.WriteLine();

// Default implementation - FIXED: Added color parameter
IVehicle car = new Car("Tesla Model 3", "Red");
car.Start(); // Uses default implementation
car.Stop();
Console.WriteLine();

// Explicit interface implementation
Service service = new Service();
((ILogger)service).Log("Application started");
((IErrorHandler)service).Log("Something went wrong");

Console.WriteLine("\n=== KEY POINTS ===");
Console.WriteLine("• Interfaces define contracts (what, not how)");
Console.WriteLine("• Classes can implement multiple interfaces");
Console.WriteLine("• All members are public by default");
Console.WriteLine("• Can have properties, methods, events, indexers");
Console.WriteLine("• Use 'I' prefix convention (IAnimal, ILogger)");
Console.WriteLine("• Supports polymorphism and loose coupling");

// Interface Basics in C#
// All type declarations (interfaces, classes) must come AFTER top-level statements

// 1. BASIC INTERFACE DEFINITION
// Interfaces define a contract - what members a class must implement
interface IAnimal
{
    // Properties (no implementation, just signature)
    string Name { get; set; }
    int Age { get; }

    // Methods (no implementation)
    void MakeSound();
    void Eat(string food);
}

// 2. IMPLEMENTING AN INTERFACE
class Dog : IAnimal
{
    // Must implement all interface members
    public string Name { get; set; }
    public int Age { get; private set; }

    public Dog(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public void MakeSound()
    {
        Console.WriteLine($"{Name} says: Woof!");
    }

    public void Eat(string food)
    {
        Console.WriteLine($"{Name} is eating {food}");
    }
}

// 3. MULTIPLE INTERFACE IMPLEMENTATION
interface IWalkable
{
    void Walk();
}

interface ISwimmable
{
    void Swim();
}

class Duck : IAnimal, IWalkable, ISwimmable
{
    public string Name { get; set; }
    public int Age { get; private set; }

    public Duck(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public void MakeSound() => Console.WriteLine("Quack!");
    public void Eat(string food) => Console.WriteLine($"Duck eating {food}");
    public void Walk() => Console.WriteLine("Duck is waddling");
    public void Swim() => Console.WriteLine("Duck is swimming");
}

// 4. INTERFACE WITH DEFAULT IMPLEMENTATION (C# 8.0+)
interface IVehicle
{
    string Model { get; }
    string Color { get; set; }

    // Default implementation
    void Start()
    {
        Console.WriteLine($"{Model} is starting...");
    }
    void Stop(); // Still requires implementation
}

class Car : IVehicle
{
    public string Model { get; set; }
    public string Color { get; set; }

    public Car(string model, string color)
    {
        Model = model;
        Color = color;
    }

    // Can use default Start() or override it
    public void Stop() => Console.WriteLine($"{Model} stopped");
}

// 5. EXPLICIT INTERFACE IMPLEMENTATION
interface ILogger
{
    void Log(string message);
}

interface IErrorHandler
{
    void Log(string message); // Same signature as ILogger.Log
}

class Service : ILogger, IErrorHandler
{
    // Explicit implementation to avoid conflict
    void ILogger.Log(string message)
    {
        Console.WriteLine($"[LOG] {message}");
    }

    void IErrorHandler.Log(string message)
    {
        Console.WriteLine($"[ERROR] {message}");
    }
}
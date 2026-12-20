namespace CsharpCourse.Lesson9.Classwork.Task1;

public class Task
{
    public void Main()
    {
        // Урок 9, задание 1

        Car car = new Car("BMW", 300, 4);
        Motorcycle mot = new Motorcycle("Yamaha", 250, false);
        car.PrintInfo();
        mot.PrintInfo();
        car.Move();
        mot.Move();
    }
}

public class Vehicle
{
    public string Brand;
    public int MaxSpeed;

    public Vehicle(string brand, int maxSpeed)
    {
        Brand = brand;
        MaxSpeed = maxSpeed;
    }

    public virtual void Move()
    {
        Console.WriteLine("Транспортное средство начало движение!");
    }

    public void PrintInfo()
    {
        Console.WriteLine("Марка: " + Brand);
        Console.WriteLine("Макс. скорость: " + MaxSpeed);
    }
}

public class Car : Vehicle
{
    public int DoorsCount;

    public Car(string brand, int maxSpeed, int doorsCount) : base(brand, maxSpeed)
    {
        DoorsCount = doorsCount;
    }

    public override void Move()
    {
        Console.WriteLine("Автомобиль " + Brand + " начал движение!");
        Console.WriteLine("Максимальная скорость: " + MaxSpeed + "км/ч");
    }
}

public class Motorcycle : Vehicle
{
    public bool HasSidecar;

    public Motorcycle(string brand, int maxSpeed, bool hasSidecar) : base(brand, maxSpeed)
    {
        HasSidecar = hasSidecar;
    }

    public override void Move()
    {
        Console.WriteLine("Мотоцикл " + Brand + " начал движение!");
        Console.WriteLine("Максимальная скорость: " + MaxSpeed + "км/ч");
    }
}

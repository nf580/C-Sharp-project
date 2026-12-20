namespace CsharpCourse.Lesson7.Classwork.Task1;

public class Task
{
    public void Main()
    {
        //Урок 7, задание 1
        Console.WriteLine("Введите марку автомобиля: ");
        string brand = Console.ReadLine();
        Console.WriteLine("Введите модель автомобиля: ");
        string model = Console.ReadLine();
        Console.WriteLine("Введите год выпуска автомобиля: ");
        int year = int.Parse(Console.ReadLine());
        Console.WriteLine("Введите, сколько топлива у автомобиля: ");
        double fuel = int.Parse(Console.ReadLine());
        Console.WriteLine("Введите, сколько километров должен проехать автомобиль: ");
        double kilometers = double.Parse(Console.ReadLine());
        Console.WriteLine("Введите, на сколько заправить автомобиль: ");
        int liters = int.Parse(Console.ReadLine());
        Car car = new Car(brand, model, year, fuel, kilometers);
        car.Refuel(liters);
        double remainder = fuel - (kilometers / 10.0);
        car.PrintInfo();
        if (car.Drive(kilometers))
        {
            Console.WriteLine("Автомобиль успешно доехал!!!");
            Console.WriteLine("Осталось топлива: " + remainder);
        }
        else
        {
            Console.WriteLine("Недостаточно топлива для поездки.");
        }
    }
}

//Урок 7, задание 1
public class Car
{
    public string Brand;
    public string Model;
    public int Year;
    public double Fuel;
    public double Kilometers;

    public Car(string brand, string model, int year, double fuel, double kilometers)
    {
        Brand = Brand;
        Model = Model;
        Year = Year;
        Fuel = Fuel;
        Kilometers = kilometers;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Автомобиль: {Brand} {Model}");
        Console.WriteLine("Топливо: " + Fuel);
        Console.WriteLine("Год произвоства: " +  Year);
    }

    public bool Drive(double kilometers)
    {
        double ratio = kilometers / Fuel;
        if (ratio <= 10)
        {

            return true;
        }
        else
        {
            return false;
        }
    }

    public void Refuel(double liters)
    {
        if (liters <= 0)
        {
            Console.WriteLine("Ошибка, введте положительное число!");
        }
        Fuel = Fuel + liters;
    }
}

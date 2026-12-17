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

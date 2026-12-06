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







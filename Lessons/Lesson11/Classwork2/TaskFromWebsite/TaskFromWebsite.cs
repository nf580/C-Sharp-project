namespace Classwork.TaskFromWebsite;

/// <summary>
/// Урок 11, задание с сайта
/// </summary>
public class TaskFromWebsite
{
    public void Main()
    {
        // Считать входные данные
        int num1 = Convert.ToInt32(Console.ReadLine());
        int num2 = Convert.ToInt32(Console.ReadLine());
        string str1 = Console.ReadLine();
        string str2 = Console.ReadLine();

        // TODO: Создать Storage<int> вместимостью 5
        Storage<int> intStorage = new Storage<int>(5);
        // TODO: Добавить два целых числа в хранилище целых чисел
        intStorage.Add(num1);
        intStorage.Add(num2);
        // TODO: Создать Storage<string> вместимостью 5
        Storage<string> stringStorage = new Storage<string>(5);
        // TODO: Добавить две строки в хранилище строк
        stringStorage.Add(str1);
        stringStorage.Add(str2);
        // TODO: Вывести результат в требуемом формате
        // Int storage: {GetAll()}
        // Количество целых чисел: {Count}
        // Первое целое число: {Get(0)}
        // String storage: {GetAll()}
        // String count: {Count}
        // First string: {Get(0)}
        Console.WriteLine($"Int storage: {intStorage.GetAll()}");
        Console.WriteLine($"Количество целых чисел: {intStorage.Count}");
        Console.WriteLine($"Первое целое число: {intStorage.Get(0)}");
        Console.WriteLine($"String storage: {stringStorage.GetAll()}");
        Console.WriteLine($"String count: {stringStorage.Count}");
        Console.WriteLine($"First string: {stringStorage.Get(0)}");
    }
}
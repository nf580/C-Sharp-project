namespace CsharpCourse.Lesson11.Classwork.Task0;

/// <summary>
/// Урок 11, задание с сайта
/// </summary>
public class Task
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

// TODO: Создать обобщённый класс Storage<T>
public class Storage<T>
{
    // TODO: Объявить закрытый массив типа T для хранения элементов
    private T[] storage;
    // TODO: Создать свойство Count для отслеживания количества хранимых элементов
    public int Count { get; private set; }
    // TODO: Создать конструктор, принимающий параметр capacity
    // и инициализирующий внутренний массив
    public Storage(int capacity)
    {
        storage = new T[capacity];
        Count = 0;
    }
    // TODO: Реализовать метод Add(T item)
    // Добавить элемент, если в хранилище есть место
    public void Add(T item)
    {
        if (Count < storage.Length)
        {
            storage[Count] = item;
            Count++;
        }
    }
    // TODO: Реализовать метод Get(int index)
    // Вернуть элемент по указанному индексу
    public T Get(int index)
    {
        if (index < 0 || index >= Count)
        {
            throw new IndexOutOfRangeException("Нет элемента с таким индексом");

        }
        return storage[index];
    }
    // TODO: Реализовать метод GetAll()
    // Вернуть все хранимые элементы, объединённые через ", "
    public string GetAll()
    {
        string result = "";

        for (int i = 0; i < Count; i++)
        {
            result += storage[i];
            if (i < Count - 1)
            {
                result += ", ";
            }
        }
        return result;
    }
}

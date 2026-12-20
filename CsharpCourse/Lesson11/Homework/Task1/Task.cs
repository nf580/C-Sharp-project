namespace CsharpCourse.Lesson11.Homework.Task1;

/// <summary>
/// Урок 11, домашка, задание 1
/// </summary>
public class Task
{
    public void Main()
    {
        History<string> strhistory = new History<string>();
        History<int> inthistory = new History<int>();

        strhistory.Add("Открыл приложение");
        strhistory.Add("Изменил настройки");
        strhistory.Add("Сохранил файл");

        inthistory.Add(1);
        inthistory.Add(5);
        inthistory.Add(10);
        inthistory.Add(15);

        Console.WriteLine("Получим последние записи: ");
        string str = strhistory.GetLast();
        int i_n_t = inthistory.GetLast();
        Console.WriteLine(str);
        Console.WriteLine(i_n_t);

        // Удалим последнии записи
        strhistory.RemoveLast();
        inthistory.RemoveLast();

        // Выведем записи:
        strhistory.PrintHistory();
        inthistory.PrintHistory();
    }
}

public class History<T>
{
    private List<T> _items = new List<T>();

    public void Add(T item)
    {
        _items.Add(item);
    }

    public T GetLast()
    {
        if (_items.Count == 0)
        {
            Console.WriteLine("История пуста, невозможно получить последнюю запись");
            return default;
        }
        return _items[_items.Count - 1];
    }

    public void RemoveLast()
    {
        if (_items.Count == 0)
        {
            Console.WriteLine("История пуста, невозможно удалить последнюю запись");
        }
        _items.RemoveAt(_items.Count - 1);
    }

    public void PrintHistory()
    {
        if (_items.Count == 0)
        {
            Console.WriteLine("История пуста");
        }
        Console.WriteLine("=============История=============");
        for (int i = 0; i < _items.Count; i++)
        {
            Console.WriteLine((i+1) + ". " + _items[i]);
        }
    }

    public int GetCount()
    {
        return _items.Count;
    }
}

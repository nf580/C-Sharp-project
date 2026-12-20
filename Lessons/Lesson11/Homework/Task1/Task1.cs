namespace Homework.Task1;

/// <summary>
/// Урок 11, домашка, задание 1
/// </summary>
public class Task1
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
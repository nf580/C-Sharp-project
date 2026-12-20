using System.Data;

namespace CsharpCourse.Lesson6.Homework.Task2;

public class Task
{
    public void Main()
    {
        //Проект 2, калькулятор
        Console.WriteLine("Введите пример, используя +, -, *, /, (, )");
        string example = Console.ReadLine();
        string result = example.Replace(" ", "");
        result = result.Replace("/", "*1.0/");
        try
        {
            DataTable table = new DataTable();

    
            object result2 = table.Compute(result, "");

    
            Console.WriteLine("Результат: " + result2);
        }
        catch (Exception)
        {
            Console.WriteLine("Ошибка: Некорректное математическое выражение (проверьте скобки или знаки).");
        }
    }
}

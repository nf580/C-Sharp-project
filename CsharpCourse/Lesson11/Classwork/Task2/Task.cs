namespace CsharpCourse.Lesson11.Classwork.Task2;

/// <summary>
/// 11 урок, 2 задание
/// </summary>
public class Task
{
    public void Main()
    {
        Pair<string, int> student = new Pair<string, int>("Алексей", 17);
        Pair<string, double> product = new Pair<string, double>("Ноутбук", 89999.99);
        Pair<int, bool> result = new Pair<int, bool>(100, true);

        student.PrintInfo();
        product.PrintInfo();
        result.PrintInfo();

        Console.WriteLine("Поменяем местами student");
        Pair<int, string> swappedStudent = student.Swap();
        swappedStudent.PrintInfo();
    }
}

public class Pair<TFirst, TSecond>
{
    TFirst First;
    TSecond Second;

    public Pair(TFirst first, TSecond second)
    {
        First = first;
        Second = second;
    }

    public void PrintInfo()
    {
        Console.WriteLine(First);
        Console.WriteLine(Second);
    }

    public Pair<TSecond, TFirst> Swap()
    {
        return new Pair<TSecond, TFirst>(Second, First);
    }
}

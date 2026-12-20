namespace CsharpCourse.Lesson11.Classwork.Task3;

/// <summary>
/// Урок 11, задание 3
/// </summary>
public class Task
{
    public void Main()
    {
        int[] numbers = { 1, 2, 3, 4, 5 };
        string[] names = { "Алексей", "Иван", "Мария" };
        double[] prices = { 10.5, 20.7, 99.9 };

        PrintArray(numbers);
        Console.WriteLine();
        PrintArray(names);
        Console.WriteLine();
        PrintArray(prices);
        Console.WriteLine();
    }

    void PrintArray<T>(T[] array)
    {
        foreach (T item in array)
        {
            Console.Write(item + " ");

        }


    }

    void Swap<T>(ref T first, ref T second)
    {
        T temp = first;
        first = second;
        second = temp;
    }
}

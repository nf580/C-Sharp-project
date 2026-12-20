namespace CsharpCourse.Lesson11.Classwork.Task2;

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

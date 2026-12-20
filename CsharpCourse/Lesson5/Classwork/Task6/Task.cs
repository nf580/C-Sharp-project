namespace CsharpCourse.Lesson5.Classwork.Task6;

public class Task
{
    public void Main()
    {
        //Задание 6

        int number = 5;
        Console.WriteLine(number);
        void AddTen(ref int number)
        {
            number = number + 10;
        }
        AddTen(ref number);
        Console.WriteLine(number);
    }
}

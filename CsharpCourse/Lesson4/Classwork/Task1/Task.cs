namespace CsharpCourse.Lesson4.Classwork.Task1;

public class Task
{
    public void Main()
    {
        //Урок 4, задание 1
        int first = Random.Shared.Next(1, 101);
        int second = Random.Shared.Next(1, 101);
        int third = Random.Shared.Next(1, 101);
        int four = Random.Shared.Next(1, 101);
        int five = Random.Shared.Next(1, 101);
        int six = Random.Shared.Next(1, 101);
        int seven = Random.Shared.Next(1, 101);
        int eight = Random.Shared.Next(1, 101);
        int nine = Random.Shared.Next(1, 101);
        int ten = Random.Shared.Next(1, 101);
        int[] randomNumbers = new int[10] { first, second, third, four, five, six, seven, eight, nine, ten };
        Console.WriteLine(string.Join(", ", randomNumbers));
        Console.WriteLine("Кол-во элементов: " + randomNumbers.Length);
    }
}

namespace CsharpCourse.Lesson5.Classwork.Task7;

public class Task
{
    public void Main()
    {
        //Задание 7
        void GetStatistics(int a, int b, int c, out int min, out int max, out int sum, out double average)
        {
            min = Math.Min(a, Math.Min(b, c));
            max = Math.Max(a, Math.Max(b, c));
            sum = a + b + c;
            average = (a + b + c) / 3;
        }
        Console.WriteLine("Введите первое число: ");
        int first = int.Parse(Console.ReadLine());
        Console.WriteLine("Введите второе число: ");
        int second = int.Parse(Console.ReadLine());
        Console.WriteLine("Введите третье число: ");
        int third = int.Parse(Console.ReadLine());

        GetStatistics(first, second, third, out int min, out int max, out int sum, out double average);
        Console.WriteLine("Минимальное число: " + min);
        Console.WriteLine("Максимальное число: " + max);
        Console.WriteLine("Сумма чисел: " + sum);
        Console.WriteLine("Среднее арифметическое чисел: " + average);
    }
}

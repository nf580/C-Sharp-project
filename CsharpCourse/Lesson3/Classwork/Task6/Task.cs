namespace CsharpCourse.Lesson3.Classwork.Task6;

public class Task
{
    public void Main()
    {
        //Задание 6
        Console.WriteLine("Игра Угадай число");
        Console.WriteLine("Вам нужно угадать число от 1 до 100");
        int random = Random.Shared.Next(1, 101);
        int first;
        int second = 0;
        Console.WriteLine("Введите число: ");
        while (true)
        {
            first = int.Parse(Console.ReadLine());
            second++;
            if (first == random)
            {
                Console.WriteLine("Вы угадали!");
                Console.WriteLine("Попыток израсходовано: " + second);
                break;
            }
            else if (first < random)
            {
                Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~");
                Console.WriteLine("Загаданное число больше");
                Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~");


            }
            else if (first > random)
            {
                Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~");
                Console.WriteLine("Загаданное число меньше");
                Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~");

            }
        }
    }
}

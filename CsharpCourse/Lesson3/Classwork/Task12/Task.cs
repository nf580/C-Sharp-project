namespace CsharpCourse.Lesson3.Classwork.Task12;

public class Task
{
    public void Main()
    {
        //Задание 12


        Console.WriteLine("Введите кол-во строк");
        int line = int.Parse(Console.ReadLine());
        Console.WriteLine("Введите кол-во столбцов");
        int column = int.Parse(Console.ReadLine());
        Console.WriteLine("Введите символ, из которого нужно сделать прямоугольник: ");
        string symbol = Console.ReadLine();

        for (int i = 0; i < line; i++)
        {
            for (int j = 0; j < column; j++)
            {
                Console.Write(symbol);
            }
            Console.WriteLine();
        }
    }
}

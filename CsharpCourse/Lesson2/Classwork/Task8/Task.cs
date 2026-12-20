namespace CsharpCourse.Lesson2.Classwork.Task8;

public class Task
{
    public void Main()
    {
        //Калькулятор, задание 8
        Console.WriteLine("Введите первое число: ");
        int first = int.Parse(Console.ReadLine());
        Console.WriteLine("Введите второе число: ");
        int second = int.Parse(Console.ReadLine());
        Console.WriteLine("Введите тип операции: *,/,+,-");
        string type = Console.ReadLine();

        int result = 0;
        bool error = true;
        switch (type)
        {
            case "+":
                result = first + second;
                break;
            case "-":
                result = first - second;
                break;
            case "*":
                result = first * second;
                break;
            case "/":
                if (second != 0)
                {
                    result = first / second;
                    break;
                }
                else
                {
                    error = false; Console.WriteLine("Ошибка, делить на 0 нельзя");
                    break;
                }
            default:
                Console.WriteLine("Ошибка, введите *, /, + или -");
                break;
        }
        if (error == true)
        {
            Console.WriteLine(result);
        }
    }
}

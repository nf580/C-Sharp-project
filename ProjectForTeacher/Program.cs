// Проект для подсчёта очков

Console.WriteLine("Привет, это программа для подсчёта количества баллов для учеников");
List<string> names = new List<string>();
int x = 0;
int y = 0;
int ballsHomeWork = 0;
int ballsClassWork = 0;
while (true)
{

    Console.WriteLine("Введите имя ученика, чтобы выйти из программы введите EXIT");
    string answer = Console.ReadLine();
    if (answer == "EXIT")
    {
        break;
    }
    names.Add(answer);

    while (true)
    {
        x++;
        Console.WriteLine($"Веедите кол-во баллов этого ученика за домашку {x} урока");
        int balls = int.Parse(Console.ReadLine());
        ballsHomeWork += balls;
        if (x == 19)
        {
            break;
        }
    }
    while (true)
    {
        y++;
        Console.WriteLine($"Веедите кол-во баллов этого ученика за классную работу {y} урока");
        int ballsClasswork = int.Parse(Console.ReadLine());
        ballsClassWork += ballsClasswork;
        if (y == 19)
        {
            break;
        }
    }




}


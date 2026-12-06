//Урок 7, задание 3 из домашки

Console.WriteLine("Что у вас за питомец?");
string type = Console.ReadLine();
Console.WriteLine("Как будут звать вашего питомца?");
string name = Console.ReadLine();
Console.WriteLine("Сколько лет вашему питомцу?");
double age = double.Parse(Console.ReadLine());

Pet pet1 = new Pet(name, type, age);
pet1.PrintInfo();
Console.WriteLine("=======================================================");
Console.WriteLine("Питомец создан, что вы хотите с ним сделать?");
while (true)
{
    Console.WriteLine("1 - покормить, 2 - поиграть, 3 - положить спать, 4 - закрыть программу, 5 - симулировать 1 час");
    int choice = int.Parse(Console.ReadLine());
    
    switch (choice)
    {
        case 1:
            pet1.Feed();
            pet1.PassTime();
            break;
        case 2:
            pet1.Play();
            pet1.PassTime();
            break;
        case 3:
            pet1.Sleep();
            pet1.PassTime();
            break;
        case 4:
            return;
        case 5:
            pet1.PassTime();
            break;
        default:
            Console.WriteLine("Ошибка, введите число от 1 до 5!");
            return;
    }
    Console.WriteLine("Прошёл час");
    pet1.PrintInfo();
    Console.WriteLine("=======================================================");
}

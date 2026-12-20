namespace CsharpCourse.Lesson2.Classwork.Task15;

public class Task
{
    public void Main()
    {
        //Задание 15
        Console.WriteLine("Введите своё имя: ");
        string namee = Console.ReadLine();
        Console.WriteLine("Введите свой возраст: ");
        int age = int.Parse(Console.ReadLine());
        Console.WriteLine("Введите начальный баланс: ");
        double balance = double.Parse(Console.ReadLine());
        Console.WriteLine("Введите тип счёта: 1 - дебетовый, 2 - накопительный, 3 - премиальный");
        int type2 = int.Parse(Console.ReadLine());
        Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
        Console.WriteLine("Выберите операцию: 1 - пополнить счёт, 2 - снять деньги, 3 - проверить баланс, 4 - получить информацию о счёте");
        int operation = int.Parse(Console.ReadLine());
        string typeOperation = "1";


        switch (operation)
        {
            case 1:
                Console.WriteLine("На какую сумму вы хотите пополнить счёт?");
                double replenishment = double.Parse(Console.ReadLine());
                if (replenishment <= 0)
                {
                    Console.WriteLine("Ошибка, сумма не может быть равна нулю или отрицательной");
                    return;
                }
                balance += replenishment;
                typeOperation = "пополнение";
                break;
            case 2:
                Console.WriteLine("Какую сумму вы хотите снять?");
                double removal = double.Parse(Console.ReadLine());
                if (removal <= 0)
                {
                    Console.WriteLine("Ошибка, сумма снятия не может быть равна нулю или отрицательной");
                    return;
                }
                if (removal > balance)
                {
                    Console.WriteLine("Ошибка, сумма снятия больше вашего баланса, если вам не хватает денег, предлагаем вам оформить выгодный кредит всего под 200% годовых! Позвоните по номеру - 900");
                    return;
                }
                if (age < 18 && removal > 5000)
                {
                    Console.WriteLine("Ошибка, вы не можете снимать больше 5000 рублей, т.к вам меньше 18 лет");
                    return;
                }
                balance -= removal;
                if (balance < 1000)
                {
                    Console.WriteLine("На вашем счёте осталось менее 1000 рублей");
                }
                typeOperation = "Снятие";
                break;
            case 3:
                Console.WriteLine(balance);
                typeOperation = "проверка баланса";
                break;
            case 4:
                if (type2 == 3)
                {
                    Console.WriteLine("Вам доступно премиальное обслуживание.");
                }
                else
                {
                    Console.WriteLine("Ваш счёт: " + type2);
                }
                typeOperation = "проверка типа счёта";
                break;
        }

        //Вывод

        Console.WriteLine("========== БАНК ==========");
        Console.WriteLine("");
        Console.WriteLine("Клиент: " + namee);
        Console.WriteLine("Возраст: " + age);
        Console.WriteLine("Тип счёта: " + type2);
        Console.WriteLine("Баланс: " + balance);
        Console.WriteLine("");
        Console.WriteLine("Результат операции: " + typeOperation);
        Console.WriteLine("==========================");
    }
}

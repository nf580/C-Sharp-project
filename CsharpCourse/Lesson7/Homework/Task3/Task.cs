namespace CsharpCourse.Lesson7.Homework.Task3;

public class Task
{
    public void Main()
    {
        // Урок 7, задание 3

        Player player1 = new Player("Boss", 5, 50,50);
        Player player2 = new Player("Bruh", 7, 60,50);
        player1.Attack();
        player2.Attack();
        player1.TakeDamage(45);
        player1.Heal(30);
        Console.WriteLine("Игрок 1");

        player1.PrintInfo();
        Console.WriteLine("Игрок 2");
        player2.PrintInfo();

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
    }
}

// Урок 7, задание 3

class Player
{
    public string Name;
    public int Level;
    public double Health;
    public double Damage;

    public Player(string name, int level, double health, double damage)
    {
        Name = name;
        Level = level;
        Health = health;
        Damage = damage;
    }

    public void Attack()
    {
        Console.WriteLine(Name + " атакует!");
        Console.WriteLine("Урон: " + Damage);
    }

    public void TakeDamage(int damage)
    {
        Health -= damage;
        
        if (Health < 0)
        {
            Health = 0;
        }
    }

    public void Heal(int health)
    {
        Health += health;
    }

    public void PrintInfo()
    {
        Console.WriteLine("==================================");
        Console.WriteLine("Имя: " + Name);
        Console.WriteLine("Уровень: " + Level);
        Console.WriteLine("Урон: " + Damage);
        Console.WriteLine("ХП: " + Health);
        Console.WriteLine("==================================");
    }
}

//Урок 7, задание 3 из домашки

class Pet
{
    public string Name;
    public string Type;
    public double Age;
    public double Hunger = 50;
    public double Energy = 100;
    public double Happyness = 50;


    public Pet(string name, string type, double age)
    {
        Name = name;
        Type = type;
        Age = age;
    }

    public void Feed()
    {
        if (Hunger <= 0)
        {
            
            Console.WriteLine("Ваш питомец не голоден!");
            return;
        }
        Hunger -= 20;
        if (Hunger <0)
        {
            Hunger = 0;
        }
        if (Hunger > 100)
        {
            Hunger = 100;
        }
        Happyness += 10;
        if (Happyness <0)
        {
            Happyness = 0;
        }
        if (Happyness > 100)
        {
            Happyness = 100;
        }
    }

    public void Play()
    {
        if (Energy > 0)
        {
            if (Hunger < 100)
            {
                Energy -= 20;
                Happyness += 20;
                Hunger += 10;
                if (Happyness < 0)
                {
                    Happyness = 0;
                }
                if (Happyness > 100)
                {
                    Happyness = 100;
                }
                if (Energy < 0)
                {
                    Energy = 0;
                }
                if (Energy > 100)
                {
                    Energy = 100;
                }
                if (Hunger < 0)
                {
                    Hunger = 0;
                }
                if (Hunger > 100)
                {
                    Hunger = 100;
                }
            }
            else
            {
                Console.WriteLine("Питомец не хочет играть, его голод равен 100");
            }

        }
        else
        {
            Console.WriteLine("Питомец не может играть, его энергия равна нулю");
        }

    }

    public void Sleep()
    {
        Energy += 30;
        if (Energy < 0)
        {
            Energy = 0;
        }
        if (Energy > 100)
        {
            Energy = 100;
        }
        Hunger += 10;
        if (Hunger < 0)
        {
            Hunger = 0;
        }
        if (Hunger > 100)
        {
            Hunger = 100;
        }
    }

    public void PassTime()
    {
        Hunger += 5;
        Energy -= 5;
        Happyness -= 5;
    }
    public void PrintInfo()
    {
        Console.WriteLine("Имя питомца: " + Name);
        Console.WriteLine("Тип питомца: " + Type);
        Console.WriteLine("Возраст питомца: " + Age);
        
        Console.WriteLine("Голод питомца: " + Hunger);
        
        Console.WriteLine("Энергия питомца: " + Energy);
        
        Console.WriteLine("Настроение питомца: " + Happyness);
        if (Happyness <= 0)
        {
            Console.WriteLine("Питомец грустит!");
        }
    }
}

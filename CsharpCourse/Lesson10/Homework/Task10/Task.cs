namespace CsharpCourse.Lesson10.Homework.Task10;

public class Task
{
    public void Main()
    {
        //Урок 10, домашка номер 10

        HashSet<string> achievements = new HashSet<string>();

        while (true)
        {
            Console.WriteLine("Выберите действие: 1 - получить достижение, 2 - проверить наличие достижения, 3 - вывести все полученные достижения, 4 - вывести количество достижений, 5 - сбросить все достижения, 6 - выйти");
            int choice = int.Parse(Console.ReadLine());
            switch (choice)
            {
                case 1:
                    earningAnAchievement(achievements);
                    break;
                case 2:
                    achievementCheck(achievements);
                    break;
                case 3:
                    displayOfAchievements(achievements);
                    break;
                case 4:
                    numberOfAchievements(achievements);
                    break;
                case 5:
                    resetAchievements(achievements);
                    break;
                case 6:
                    return;
                default:
                    Console.WriteLine("Введите либо 1, либо 2, либо 3, либо 4, либо 5");
                    break;
            }
        }





        void earningAnAchievement(HashSet<string> achievements)
        {
            Console.WriteLine("Напишите, какое достижение вы получили");
            string achievement = Console.ReadLine();
            if (achievements.Add(achievement))
            {
                Console.WriteLine($"Достижение {achievement} успешно добавлено!");
            }
            else
            {
                Console.WriteLine($"Достижение {achievement} уже есть!");
            }
        }

        void achievementCheck(HashSet<string> achievements)
        {
            Console.WriteLine("Напишите, какое достижение нужно проверить?");
            string achievement = Console.ReadLine();
            if (achievements.Contains(achievement))
            {
                Console.WriteLine($"Достижение {achievement} есть!");
            }
            else
            {
                Console.WriteLine($"Достижения {achievement} нету!");
            }
        }

        void displayOfAchievements(HashSet<string> achievements)
        {
            Console.WriteLine("==========Достижения==========");
            for (int i = 0; i < achievements.Count; i++)
            {
                Console.WriteLine((i + 1) + "." + achievements.ElementAt(i));
            }
            Console.WriteLine("==============================");
        }

        void numberOfAchievements(HashSet<string> achievemnts)
        {
            Console.WriteLine($"Количество достижений: {achievements.Count}");
        }

        void resetAchievements(HashSet<string> achievemnts)
        {
            Console.WriteLine("Вы точно хотите сбросить все достижения?(Да/нет)");
            string choice = Console.ReadLine();
            switch (choice)
            {
                case "да":
                    achievements.Clear();
                    Console.WriteLine("Достижения успешно стёрты");
                    break;
                case "Да":
                    achievements.Clear();
                    Console.WriteLine("Достижения успешно стёрты");
                    break;
                default:
                    Console.WriteLine("Достижения НЕ стёрты");
                    return;
            }
        }
    }
}

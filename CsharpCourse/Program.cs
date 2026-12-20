var tasks = new (string Description, Action Run)[]
{
    ("Урок 1 / Classwork / задание 1", () => new CsharpCourse.Lesson1.Classwork.Task1.Task().Main()),
    ("Урок 1 / Classwork / задание 10", () => new CsharpCourse.Lesson1.Classwork.Task10.Task().Main()),
    ("Урок 1 / Classwork / задание 11", () => new CsharpCourse.Lesson1.Classwork.Task11.Task().Main()),
    ("Урок 1 / Classwork / задание 2", () => new CsharpCourse.Lesson1.Classwork.Task2.Task().Main()),
    ("Урок 1 / Classwork / задание 3", () => new CsharpCourse.Lesson1.Classwork.Task3.Task().Main()),
    ("Урок 1 / Classwork / задание 4", () => new CsharpCourse.Lesson1.Classwork.Task4.Task().Main()),
    ("Урок 1 / Classwork / задание 5", () => new CsharpCourse.Lesson1.Classwork.Task5.Task().Main()),
    ("Урок 1 / Classwork / задание 6", () => new CsharpCourse.Lesson1.Classwork.Task6.Task().Main()),
    ("Урок 1 / Classwork / задание 7", () => new CsharpCourse.Lesson1.Classwork.Task7.Task().Main()),
    ("Урок 1 / Classwork / задание 8", () => new CsharpCourse.Lesson1.Classwork.Task8.Task().Main()),
    ("Урок 1 / Classwork / задание 9", () => new CsharpCourse.Lesson1.Classwork.Task9.Task().Main()),
    ("Урок 2 / Classwork / задание 13", () => new CsharpCourse.Lesson2.Classwork.Task13.Task().Main()),
    ("Урок 2 / Classwork / задание 15", () => new CsharpCourse.Lesson2.Classwork.Task15.Task().Main()),
    ("Урок 2 / Classwork / задание 8", () => new CsharpCourse.Lesson2.Classwork.Task8.Task().Main()),
    ("Урок 3 / Classwork / задание 12", () => new CsharpCourse.Lesson3.Classwork.Task12.Task().Main()),
    ("Урок 3 / Classwork / задание 6", () => new CsharpCourse.Lesson3.Classwork.Task6.Task().Main()),
    ("Урок 4 / Classwork / задание 1", () => new CsharpCourse.Lesson4.Classwork.Task1.Task().Main()),
    ("Урок 4 / Classwork / задание 15", () => new CsharpCourse.Lesson4.Classwork.Task15.Task().Main()),
    ("Урок 5 / Classwork / задание 1", () => new CsharpCourse.Lesson5.Classwork.Task1.Task().Main()),
    ("Урок 5 / Classwork / задание 10", () => new CsharpCourse.Lesson5.Classwork.Task10.Task().Main()),
    ("Урок 5 / Classwork / задание 6", () => new CsharpCourse.Lesson5.Classwork.Task6.Task().Main()),
    ("Урок 5 / Classwork / задание 7", () => new CsharpCourse.Lesson5.Classwork.Task7.Task().Main()),
    ("Урок 6 / Classwork / задание 1", () => new CsharpCourse.Lesson6.Classwork.Task1.Task().Main()),
    ("Урок 6 / Classwork / задание 2", () => new CsharpCourse.Lesson6.Classwork.Task2.Task().Main()),
    ("Урок 6 / Homework / задание 1", () => new CsharpCourse.Lesson6.Homework.Task1.Task().Main()),
    ("Урок 6 / Homework / задание 2", () => new CsharpCourse.Lesson6.Homework.Task2.Task().Main()),
    ("Урок 7 / Classwork / задание 1", () => new CsharpCourse.Lesson7.Classwork.Task1.Task().Main()),
    ("Урок 7 / Homework / задание 3", () => new CsharpCourse.Lesson7.Homework.Task3.Task().Main()),
    ("Урок 8 / Classwork / задание 2", () => new CsharpCourse.Lesson8.Classwork.Task2.Task().Main()),
    ("Урок 9 / Classwork / задание 1", () => new CsharpCourse.Lesson9.Classwork.Task1.Task().Main()),
    ("Урок 9 / Homework / задание 2", () => new CsharpCourse.Lesson9.Homework.Task2.Task().Main()),
    ("Урок 10 / Classwork / задание 1", () => new CsharpCourse.Lesson10.Classwork.Task1.Task().Main()),
    ("Урок 10 / Homework / задание 10", () => new CsharpCourse.Lesson10.Homework.Task10.Task().Main()),
    ("Урок 11 / Classwork / задание 4", () => new CsharpCourse.Lesson11.Classwork.Task0.Task().Main()),
    ("Урок 11 / Classwork / задание 1", () => new CsharpCourse.Lesson11.Classwork.Task1.Task().Main()),
    ("Урок 11 / Classwork / задание 2", () => new CsharpCourse.Lesson11.Classwork.Task2.Task().Main()),
    ("Урок 11 / Classwork / задание 3", () => new CsharpCourse.Lesson11.Classwork.Task3.Task().Main()),
    ("Урок 11 / Homework / задание 1", () => new CsharpCourse.Lesson11.Homework.Task1.Task().Main()),
};

while (true)
{
    Console.WriteLine("Выберите задание для запуска (0 — выход):");
    for (int i = 0; i < tasks.Length; i++)
    {
        Console.WriteLine($"{i + 1}. {tasks[i].Description}");
    }

    if (!int.TryParse(Console.ReadLine(), out int choice))
    {
        Console.WriteLine("Введите номер из списка.");
        continue;
    }

    if (choice == 0)
    {
        break;
    }

    if (choice < 1 || choice > tasks.Length)
    {
        Console.WriteLine("Задания с таким номером нет.");
        continue;
    }

    Console.Clear();
    tasks[choice - 1].Run();
    Console.ReadKey();
}

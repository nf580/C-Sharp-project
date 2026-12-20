namespace CsharpCourse.Lesson6.Classwork.Task2;

public class Task
{
    public void Main()
    {
        //Задание 2
        string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        string file = Path.Combine(desktopPath, "data.txt");
        try
        {
            Console.WriteLine("Открываем файл....");
            string content = File.ReadAllText(file);
            Console.WriteLine("Содержимое файла: ");
            Console.WriteLine(content);
            Console.WriteLine("==============================================================");
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Файл не найден!");

        }
        finally
        {
            Console.WriteLine("Работа с файлом завершена.");
        }
    }
}

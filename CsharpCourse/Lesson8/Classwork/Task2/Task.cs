namespace CsharpCourse.Lesson8.Classwork.Task2;

public class Task
{
    public void Main()
    {
        // Урок 8, задание 2

        SmartLamp smartlamp1 = new SmartLamp();
        SmartLamp smartlamp2 = new SmartLamp();
        smartlamp1.TurnOn();
        smartlamp1.SetBrightness(12);
        smartlamp2.SetBrightness(150);
        smartlamp2.TurnOff();
        smartlamp1.PrintInfo();
        smartlamp2.PrintInfo();
    }
}

public class SmartLamp
{
    private bool _isOn;
    private int _brightness;

    public SmartLamp()
    {
        _isOn = true;
        _brightness = 50;
    }

    public void TurnOn()
    {
        _isOn = true;
    }

    public void TurnOff()
    {
        _isOn = false;
    }

    public bool SetBrightness(int brightness)
    {
        if (brightness < 0)
        {
            Console.WriteLine("Ошибка! Яркость не может быть отрицательной!");
            return false;
        }
        if (brightness > 100)
        {
            Console.WriteLine("Ошибка! Яркость не может быть больше ста!");
            return false;
        }
        else
        {
            _brightness = brightness;
            return true;
        }
    }

    public void PrintInfo()
    {
        string state = "Включена";
        if (_isOn)
        {
            state = "Включена";
        }
        if (_isOn = false)
        {
            state = "Выключена";
        }
        Console.WriteLine("======= УМНАЯ ЛАМПА =======");
        Console.WriteLine("");
        Console.WriteLine("Состояние: " + state);
        Console.WriteLine("Яркость: " + _brightness + "%");
    }
}

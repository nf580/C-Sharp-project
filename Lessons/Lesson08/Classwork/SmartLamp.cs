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

// Урок 11, задание 1

Storage<int> numberStorage = new Storage<int>();
Storage<string> nameStorage = new Storage<string>();
Storage<double> priceStorage = new Storage<double>();

//Сохраним в них значения
numberStorage.SetValue(100);
nameStorage.SetValue("Nikita");
priceStorage.SetValue(3.141596);

int number = numberStorage.GetValue();
Console.WriteLine(number);

string name = nameStorage.GetValue();
Console.WriteLine(name);

double price = priceStorage.GetValue();
Console.WriteLine(price);

class Storage<T>
{
    T Value;
    
    public void SetValue(T value)
    {
        Value = value;
    }

    public T GetValue() 
    { 
        return Value;
    }
}


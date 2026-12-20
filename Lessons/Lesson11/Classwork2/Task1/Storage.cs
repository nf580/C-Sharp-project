namespace Classwork.Task1;

public class Storage<T>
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
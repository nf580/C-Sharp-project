// Урок 9, задание 2

public abstract class Shape
{
    public string Name;
    public double S;

    public Shape(string name)
    {
        Name = name;
    }

    public abstract double CalculateArea();

    public virtual void PrintInfo()
    {

    }
}

public class Circle : Shape
{
    public double Radius;

    public Circle(string name, double radius) : base(name)
    {
        Radius = radius;
    }

    public override double CalculateArea()
    {
        S = Math.PI * Radius;
        return S;
    }
}

public class Rectangle : Shape
{
    public double Width;
    public double Height;

    public Rectangle(string name, double width, double height) : base(name)
    {
        Width = width;
        Height = height;
    }

    public override double CalculateArea()
    {
        S = Width * Height;
        return S;
    }
}

public class Triangle : Shape
{
    public double Base;
    public double Height;

    public Triangle(string name, double bAse, double height) : base(name)
    {
        Base = bAse;
        Height = height;
    }

    public override double CalculateArea()
    {
        S = Base * Height / 2;
        return S;
    }
}
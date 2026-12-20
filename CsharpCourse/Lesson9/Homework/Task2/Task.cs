namespace CsharpCourse.Lesson9.Homework.Task2;

public class Task
{
    public void Main()
    {
        // Урок 9, задание 2

        Circle circle = new Circle("Circle", 30);
        Triangle tri = new Triangle("Triangle", 10, 20);
        Rectangle rec = new Rectangle("Rectangle", 10, 20);
        Shape[] shapes = { rec, tri, circle };

        foreach (var shape in shapes)
        {
            shape.PrintInfo();
            Console.WriteLine("===============================");
        }
    }
}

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
        
        Console.WriteLine("Площадь: " +  CalculateArea());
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
        S = Math.PI * Radius * Radius;
        return S;
    }

    public override void PrintInfo()
    {
        Console.WriteLine("Фигура: " + Name);
        Console.WriteLine("Радиус: " +  Radius);
        base.PrintInfo();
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

    public override void PrintInfo()
    {
        Console.WriteLine("Фигура: " + Name);
        Console.WriteLine("Длина: " + Height);
        Console.WriteLine("Ширина: " + Width);
        base.PrintInfo();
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

    public override void PrintInfo()
    {
        Console.WriteLine("Фигура: " + Name);
        Console.WriteLine("Основание: " + Base);
        Console.WriteLine("Высота: " + Height);
        base.PrintInfo();
    }
}

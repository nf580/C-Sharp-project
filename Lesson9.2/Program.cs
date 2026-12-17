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
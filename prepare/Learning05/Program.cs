using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
        List<Shape> shapes = new List<Shape>();
        Shape square = new Square("blue", 30000);
        Shape rectangle = new Rectangle("red", 5000, 60000);
        Shape circle = new Circle("purple", 50000);
        shapes.Add(square);
        shapes.Add(rectangle);
        shapes.Add(circle);

        foreach (Shape shape in shapes)
        {
            string color = shape.GetColor();
            double area =  shape.GetArea();
            Console.WriteLine($"The {color} shape has an area of {area}");
        }
    }
}
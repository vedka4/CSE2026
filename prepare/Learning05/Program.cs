using System;

class Program
{
    static void Main(string[] args)
    {
        List<Shape> shapes = new List<Shape>();
        shapes.Add(new Rectangle("Green", 3.5, 4.2));
        shapes.Add(new Circle("Red", 5));
        shapes.Add(new Square("Red", 5.5));

        foreach(Shape shape in shapes)
        {
            Console.WriteLine($"{shape.GetColor()}, {shape.GetArea()}");
        }

    }
}
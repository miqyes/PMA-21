using System;

internal class Program
{
    static void Main()
    {
        
        Color red = new Red();
        Color blue = new Blue();
        Color green = new Green();

        
        Shape circle = new Circle(radius: 5, color: red);
        Shape rectangle = new Rectangle(width: 4, height: 7, color: blue);
        Shape square = new Square(side: 6, color: green);

        
        Console.WriteLine(circle);
        Console.WriteLine(rectangle);
        Console.WriteLine(square);
    }
}

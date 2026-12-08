namespace Task7Bridge;

class Program
{
    static void Main()
    {
        IColor red = new RedColor();
        IColor green = new GreenColor();
        IColor blue = new BlueColor();

        List<Shape> shapes = new List<Shape>();
        shapes.Add(new Circle(5, red));
        shapes.Add(new Rectangle(4, 6, green));
        shapes.Add(new Square(3, blue));
        shapes.Add(new Circle(1.5, green));
        shapes.Add(new Square(2, red));

        Console.WriteLine("===== Shapes =====");
        foreach (Shape shape in shapes)
            Console.WriteLine(shape.GetInfo());

        Console.WriteLine();
        Console.WriteLine("===== Change color of the first shape =====");
        Shape first = shapes[0];
        Console.WriteLine($"Before: {first.Draw()}");
        first.SetColor(blue);
        Console.WriteLine($"After:  {first.Draw()}");

        Console.WriteLine();
        Console.WriteLine("===== Errors =====");

        try
        {
            Shape wrong = new Circle(-2, red);
            Console.WriteLine(wrong.GetInfo());
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Cannot create circle: {ex.Message}");
        }

        try
        {
            Shape wrong = new Rectangle(4, 0, green);
            Console.WriteLine(wrong.GetInfo());
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Cannot create rectangle: {ex.Message}");
        }

        try
        {
            Shape wrong = new Square(2, null);
            Console.WriteLine(wrong.GetInfo());
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Cannot create square: {ex.Message}");
        }
    }
}

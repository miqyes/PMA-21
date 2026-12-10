namespace figureClass;

public class Circle : Figure
{
    private double radius;

    public Circle(double radius, IColour colour) : base(colour)
    {
        if (radius <= 0)
        {
            throw new Exception("Радіус має бути додатним!");
        }

        this.radius = radius;
    }

    public override double Area()
    {
        return Math.PI * radius * radius;
    }

    public override double Perimeter()
    {
        return 2 * Math.PI * radius;
    }

    public override void Draw()
    {
        Console.WriteLine($"Circle with a radius: {radius}");
        Console.WriteLine($"Color: {colour.GetColourName()}");
        Console.WriteLine($"Perimeter: {Perimeter()}");
        Console.WriteLine($"Area: {Area()}");
    }
}

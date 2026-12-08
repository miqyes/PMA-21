namespace FigureBridge;

public class Circle : Figure, IPerimeterCalculate, IAreaCalculate
{
    private double radius;

    public Circle() : base(new NoColour())
    {
        throw new Exception($"Cannot create a figure with colour: {colour.GetColourName()}. The radius is not set, so the perimeter and area cannot be calculated");
    }

    public Circle(double radius, IColour colour) : base(colour)
    {
        if (radius <= 0)
        {
            throw new Exception("Such a circle does not exist (the radius must be positive)");
        }
        this.radius = radius;
    }

    public double Area()
    {
        return Math.PI * radius * radius;
    }

    public double Perimeter()
    {
        return 2 * Math.PI * radius;
    }

    public override void Draw()
    {
        Console.WriteLine($" Circle with radius: {radius} \n Colour: {colour.GetColourName()} \n Perimeter: {Perimeter():F2} \n Area: {Area():F2}");
    }
}
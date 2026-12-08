namespace FigureBridge;

public class Rectangle : Figure, IAreaCalculate, IPerimeterCalculate
{
    private double width;
    private double height;

    public Rectangle() : base(new NoColour())
    {
        throw new Exception($"Cannot create a figure with colour: {colour.GetColourName()}. The sides are not set, so the perimeter and area cannot be calculated");
    }

    public Rectangle(double width, double height, IColour colour) : base(colour)
    {
        if (width <= 0 || height <= 0)
        {
            throw new Exception("A rectangle with zero or negative sides does not exist");
        }
        this.width = width;
        this.height = height;
    }

    public double Perimeter()
    {
        return 2 * (width + height);
    }

    public double Area()
    {
        return width * height;
    }

    public override void Draw()
    {
        Console.WriteLine($" Rectangle with width: {width} and height: {height} \n Colour: {colour.GetColourName()} \n Perimeter: {Perimeter()} \n Area: {Area()}");
    }
}
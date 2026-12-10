namespace figureClass;

public class Rectangle : Figure
{
    protected double width;
    protected double height;

    public Rectangle(double width, double height, IColour colour)
        : base(colour)
    {
        if (width <= 0 || height <= 0)
        {
            throw new Exception("Сторони прямокутника мають бути додатними!");
        }

        this.width = width;
        this.height = height;
    }

    public override double Area()
    {
        return width * height;
    }

    public override double Perimeter()
    {
        return 2 * (width + height);
    }

    public override void Draw()
    {
        Console.WriteLine($"Rectangle with a wigth: {width} and height: {height}");
        Console.WriteLine($"Color: {colour.GetColourName()}");
        Console.WriteLine($"Perimeter: {Perimeter()}");
        Console.WriteLine($"Area: {Area()}");
    }
}

namespace figureClass;

public class Square : Rectangle
{
    private double side;

    public Square(double side, IColour colour)
        : base(side, side, colour)
    {
        this.side = side;
    }

    public override void Draw()
    {
        Console.WriteLine($"Square with a side: {side}");
        Console.WriteLine($"Color: {colour.GetColourName()}");
        Console.WriteLine($"Perimetr: {Perimeter()}");
        Console.WriteLine($"Area: {Area()}");
    }
}

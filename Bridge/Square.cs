namespace FigureBridge;

public class Square : Rectangle
{
    private double side;

    public Square() : base()
    {
        throw new Exception($"Cannot create a figure with colour: {colour.GetColourName()}. The side is not set, so the perimeter and area cannot be calculated");
    }

    public Square(double side, IColour colour) : base(side, side, colour)
    {
        this.side = side;
    }

    public override void Draw()
    {
        Console.WriteLine($" Square with side: {side} \n Colour: {colour.GetColourName()} \n Perimeter: {Perimeter()} \n Area: {Area()}");
    }
}
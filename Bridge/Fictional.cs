namespace FigureBridge;

public class Fictional : Figure, IAreaCalculate, IPerimeterCalculate
{
    public Fictional() : base(new NoColour())
    {
    }

    double IAreaCalculate.Area()
    {
        throw new Exception(" Area does not exist because the figure is fictional or not defined!");
    }

    double IPerimeterCalculate.Perimeter()
    {
        throw new Exception(" Perimeter does not exist because the figure is fictional or not defined!");
    }

    public override void Draw()
    {
        Console.WriteLine($" Non-existent figure \n Colour: {colour.GetColourName()}");
    }
}
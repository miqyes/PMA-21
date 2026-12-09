class Square : Rectangle
{
    public double Side => Width;

    public Square(double side, Color color) : base(side, side, color)
    {
    }

    public override string GetDescription() => $"Square (side = {Side})";
}

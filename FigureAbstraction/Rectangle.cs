class Rectangle : Shape
{
    public double Width { get; set; }
    public double Height { get; set; }

    public Rectangle(double width, double height, Color color) : base(color)
    {
        Width = width;
        Height = height;
    }

    public override double CalculateArea() => Width * Height;

    public override double CalculatePerimeter() => 2 * (Width + Height);

    public override string GetDescription() => $"Rectangle ({Width} x {Height})";
}
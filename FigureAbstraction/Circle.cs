using System;

class Circle : Shape
{
    public double Radius { get; set; }

    public Circle(double radius, Color color) : base(color)
    {
        Radius = radius;
    }

    public override double CalculateArea() => Math.PI * Radius * Radius;

    public override double CalculatePerimeter() => 2 * Math.PI * Radius;

    public override string GetDescription() => $"Circle (radius = {Radius})";
}
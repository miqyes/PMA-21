using System;

abstract class Shape
{
    protected readonly Color color; 

   
    protected Shape(Color color)
    {
        this.color = color;
    }

    public abstract double CalculatePerimeter();

    public abstract double CalculateArea();

    public abstract string GetDescription();

    public override string ToString()
    {
        return GetDescription() + " (color: " + color.GetName() + "): perimeter = "
            + Math.Round(CalculatePerimeter(), 2) + ", area = "
            + Math.Round(CalculateArea(), 2);
    }
}

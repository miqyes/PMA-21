namespace figureClass;

abstract public class Figure : IAreaCalculate, IPerimeterCalculate
{
    protected IColour colour;

    protected Figure(IColour colour)
    {
        this.colour = colour;
    }

    abstract public double Area();

    abstract public double Perimeter();

    abstract public void Draw();
}

namespace FigureBridge;

public abstract class Figure
{
    protected IColour colour;

    protected Figure(IColour colour)
    {
        this.colour = colour;
    }

    protected Figure()
    {
        this.colour = new NoColour();
    }

    public abstract void Draw();
}
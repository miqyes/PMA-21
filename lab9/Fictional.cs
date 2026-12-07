namespace abstraction;

public class Fictional : Shape, IPerim, IArea
{
    public Fictional(IColour colour) : base(colour)
    {
    }

    double IPerim.GetPerim()
    {
        throw new NotSupportedException("This figure does not have a perimeter!");
    }

    double IArea.GetArea()
    {
        throw new NotSupportedException("This figure does not have an area!");
    }
}

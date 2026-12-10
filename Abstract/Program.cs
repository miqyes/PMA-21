using figureClass;

class Program
{
    private const string tab = "________________________";

    static void Main()
    {
        IColour red = new RedColour();
        IColour blue = new BlueColour();
        IColour green = new GreenColour();

        try
        {
            Figure circle = new Circle(5, red);

            circle.Draw();

            Console.WriteLine(tab);
        }
        catch (Exception exception)
        {
            Console.WriteLine($"Error: {exception.Message}");
        }

        try
        {
            Figure rectangle = new Rectangle(4, 6, blue);

            rectangle.Draw();

            Console.WriteLine(tab);
        }
        catch (Exception exception)
        {
            Console.WriteLine($"Error: {exception.Message}");
        }

        try
        {
            Figure square = new Square(4, green);

            square.Draw();

            Console.WriteLine(tab);
        }
        catch (Exception exception)
        {
            Console.WriteLine($"Error: {exception.Message}");
        }
    }
}

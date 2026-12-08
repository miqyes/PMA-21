namespace FigureBridge;

class Program
{
    private const string Line = "____________________ \n";

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        IColour red = new RedColour();
        IColour blue = new BlueColour();
        IColour green = new GreenColour();

        try
        {
            Figure redCircle = new Circle(1, red);
            redCircle.Draw();
            Console.WriteLine(Line);
        }
        catch (Exception exception)
        {
            Console.WriteLine($"Error: {exception.Message}");
        }

        try
        {
            Figure blueRectangle = new Rectangle(5, 6, blue);
            blueRectangle.Draw();
            Console.WriteLine(Line);
        }
        catch (Exception exception)
        {
            Console.WriteLine($"Error: {exception.Message}");
        }

        try
        {
            Figure greenSquare = new Square(4, green);
            greenSquare.Draw();
            Console.WriteLine(Line);
        }
        catch (Exception exception)
        {
            Console.WriteLine($"Error: {exception.Message}");
        }

        try
        {
            Figure nonExistentCircle = new Circle();
        }
        catch (Exception exception)
        {
            Console.WriteLine($"Error: {exception.Message}");
            Console.WriteLine(Line);
        }

        try
        {
            Figure nonExistent = new Fictional();
            nonExistent.Draw();
        }
        catch (Exception exception)
        {
            Console.WriteLine($"Error: {exception.Message}");
        }
    }
}
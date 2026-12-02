namespace TaskSeven;

public abstract class Shape: Area, Perimetr {
    protected Color color;

    protected Shape(Color color) {
        this.color = color;
    }

    public abstract string Name {
        get;
    }

    public abstract double GetArea();
    public abstract double GetPerimetr();

    public void Draw() {
        Console.ForegroundColor = color.ConsoleColor; 
        Console.Write($"{color.Name} {Name}");       
        Console.ResetColor();       
        Console.WriteLine($": Area = {Math.Round(GetArea(), 2)}, perimetr = {Math.Round(GetPerimetr(), 2)};");
    }
}

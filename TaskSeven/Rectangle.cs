namespace TaskSeven;

public class Rectangle : Shape {
    protected double width;
    protected double height;

    public Rectangle(double width, double height, Color color) : base(color) {
        this.width = width;
        this.height = height;
    }

    public override string Name => "Rectangle";
    public override double GetArea() => width * height;
    public override double GetPerimetr() => 2 * (width + height);
}

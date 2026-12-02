namespace TaskSeven;

public class Circle : Shape {
    private double radius;

    public Circle(double radius, Color color) : base(color) {
        this.radius = radius;
    }

    public override string Name => "Circle";
    public override double GetArea() => Math.PI * radius * radius;
    public override double GetPerimetr() => 2 * Math.PI * radius;
}

namespace Task7Bridge;

public abstract class Shape
{
    protected IColor color;

    protected Shape(IColor color)
    {
        SetColor(color);
    }

    public abstract string Name { get; }

    public abstract double GetArea();

    public abstract double GetPerimeter();

    public void SetColor(IColor color)
    {
        if (color == null)
            throw new ArgumentNullException(nameof(color), "color cannot be null");

        this.color = color;
    }

    public string Draw()
    {
        return color.Fill(Name);
    }

    public string GetInfo()
    {
        return $"{Draw()}. Area = {GetArea():F2}, Perimeter = {GetPerimeter():F2}";
    }
}

public class Circle : Shape
{
    private readonly double radius;

    public Circle(double radius, IColor color) : base(color)
    {
        if (radius <= 0)
            throw new ArgumentException("radius must be positive");

        this.radius = radius;
    }

    public override string Name
    {
        get { return $"Circle (r = {radius})"; }
    }

    public override double GetArea()
    {
        return Math.PI * radius * radius;
    }

    public override double GetPerimeter()
    {
        return 2 * Math.PI * radius;
    }
}

public class Rectangle : Shape
{
    private readonly double width;
    private readonly double height;

    public Rectangle(double width, double height, IColor color) : base(color)
    {
        if (width <= 0 || height <= 0)
            throw new ArgumentException("width and height must be positive");

        this.width = width;
        this.height = height;
    }

    public override string Name
    {
        get { return $"Rectangle ({width} x {height})"; }
    }

    public override double GetArea()
    {
        return width * height;
    }

    public override double GetPerimeter()
    {
        return 2 * (width + height);
    }
}

public class Square : Shape
{
    private readonly double side;

    public Square(double side, IColor color) : base(color)
    {
        if (side <= 0)
            throw new ArgumentException("side must be positive");

        this.side = side;
    }

    public override string Name
    {
        get { return $"Square (side = {side})"; }
    }

    public override double GetArea()
    {
        return side * side;
    }

    public override double GetPerimeter()
    {
        return 4 * side;
    }
}

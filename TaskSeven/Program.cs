using System;
namespace TaskSeven;

class Program {
    static void Main() {
        Shape[] figures = { new Circle(3, new Red()), new Rectangle(5, 4, new Green()), new Square(7, new Blue()) };
        foreach (Shape f in figures)
        {
            f.Draw();
        }
    }
}

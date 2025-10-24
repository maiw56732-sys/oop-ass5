using System;

interface IShape
{
    double Area { get; }
    void DisplayShapeInfo();
}

interface ICircle : IShape { }
interface IRectangle : IShape { }

class Circle : ICircle
{
    public double Radius { get; set; }
    public double Area => Math.PI * Radius * Radius;
    public void DisplayShapeInfo()
    {
        Console.WriteLine($"Circle - Radius: {Radius}, Area: {Area}");
    }
}

class Rectangle : IRectangle
{
    public double Width { get; set; }
    public double Height { get; set; }
    public double Area => Width * Height;
    public void DisplayShapeInfo()
    {
        Console.WriteLine($"Rectangle - Width: {Width}, Height: {Height}, Area: {Area}");
    }
}

class Program
{
    static void Main()
    {
        Circle c = new Circle { Radius = 5 };
        Rectangle r = new Rectangle { Width = 4, Height = 6 };
        c.DisplayShapeInfo();
        r.DisplayShapeInfo();
    }
}

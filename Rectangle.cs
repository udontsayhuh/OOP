namespace OOPDemo;

/// <summary>
/// INHERITANCE: Rectangle inherits from Shape and gains its members.
/// </summary>
public class Rectangle : Shape
{
    // ENCAPSULATION: Private fields for dimensions.
    private double _width;
    private double _height;

    public double Width
    {
        get => _width;
        set => _width = value > 0 ? value : throw new ArgumentException("Width must be positive.");
    }

    public double Height
    {
        get => _height;
        set => _height = value > 0 ? value : throw new ArgumentException("Height must be positive.");
    }

    public Rectangle(string name, double width, double height) : base(name)
    {
        Width = width;
        Height = height;
    }

    /// <summary>
    /// POLYMORPHISM: Override - provides Rectangle-specific implementation.
    /// </summary>
    public override double GetArea() => Width * Height;

    public override void DisplayInfo()
    {
        Console.WriteLine($"Rectangle '{Name}': {Width} x {Height}, Area: {GetArea():F2}");
    }
}

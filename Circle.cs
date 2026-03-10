namespace OOPDemo;

/// <summary>
/// INHERITANCE: Circle inherits from Shape.
/// </summary>
public class Circle : Shape
{
    private double _radius;

    public double Radius
    {
        get => _radius;
        set => _radius = value > 0 ? value : throw new ArgumentException("Radius must be positive.");
    }

    public Circle(string name, double radius) : base(name)
    {
        Radius = radius;
    }

    /// <summary>
    /// POLYMORPHISM: Override - Circle uses π * r² for area.
    /// </summary>
    public override double GetArea() => Math.PI * Radius * Radius;

    public override void DisplayInfo()
    {
        Console.WriteLine($"Circle '{Name}': Radius = {Radius}, Area: {GetArea():F2}");
    }
}

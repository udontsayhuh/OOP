namespace OOPDemo;

/// <summary>
/// ABSTRACTION: Abstract base class that hides implementation details
/// and defines the contract that all shapes must follow.
/// </summary>
public abstract class Shape
{
    // ENCAPSULATION: Private field - external code cannot access it directly.
    // The name is exposed only through the public property.
    private string _name = string.Empty;

    /// <summary>
    /// ENCAPSULATION: Public property with validation.
    /// Protects the internal state while allowing controlled access.
    /// </summary>
    public string Name
    {
        get => _name;
        set => _name = string.IsNullOrWhiteSpace(value) ? "Unnamed Shape" : value;
    }

    protected Shape(string name)
    {
        Name = name;
    }

    /// <summary>
    /// ABSTRACTION: Abstract method - no implementation here.
    /// Each derived class must provide its own implementation.
    /// </summary>
    public abstract double GetArea();

    /// <summary>
    /// Virtual method - can be overridden by derived classes (POLYMORPHISM).
    /// Provides a default implementation.
    /// </summary>
    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Shape: {Name}, Area: {GetArea():F2}");
    }
}

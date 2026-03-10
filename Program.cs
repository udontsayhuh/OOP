using OOPDemo;

// ============================================================
// Demo: Four Pillars of OOP in C#
// ============================================================
// 1. ENCAPSULATION - Data (private fields) + behavior (methods) in one unit; access via properties.
// 2. ABSTRACTION   - Shape is abstract; we work with the idea of a "shape" without knowing concrete type.
// 3. INHERITANCE   - Rectangle and Circle inherit from Shape (Name, GetArea contract, DisplayInfo).
// 4. POLYMORPHISM  - Same call (GetArea, DisplayInfo) behaves differently for each concrete shape.
// ============================================================

// Polymorphism: Store different shape types in a single collection (Shape reference).
var shapes = new List<Shape>
{
    new Rectangle("Desktop", 4.0, 2.5),
    new Circle("Plate", 3.0),
    new Rectangle("Book", 8.0, 10.0),
    new Circle("Clock", 5.0)
};

Console.WriteLine("--- Four Pillars of OOP Demo ---\n");

foreach (var shape in shapes)
{
    // Polymorphism: Same method call, different behavior per concrete type.
    shape.DisplayInfo();
}

Console.WriteLine("\n--- Total area (treating all as Shape) ---");
double totalArea = shapes.Sum(s => s.GetArea());
Console.WriteLine($"Total area: {totalArea:F2}");

// Encapsulation in action: we use properties, not direct field access.
var rect = new Rectangle("Sample", 5, 4);
Console.WriteLine($"\nEncapsulation: Rectangle name via property = '{rect.Name}'");

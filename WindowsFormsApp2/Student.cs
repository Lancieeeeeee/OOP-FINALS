// Student.cs

using System;

// INHERITANCE: This class 'inherits' from the Person class.
// It gets all the public and protected members of Person (Id, Name).
public class Student : Person
{
    // ENCAPSULATION: These fields are private to the Student class.
    private string major;
    private double gpa;

    // Public properties with validation logic in the setter.
    public string Major { get => major; set => major = value; }

    public double Gpa
    {
        get => gpa;
        set
        {
            // Example of validation logic within a property setter.
            if (value < 0.0 || value > 4.0)
            {
                // Throw an exception if the value is invalid.
                throw new ArgumentOutOfRangeException("GPA must be between 0.0 and 4.0.");
            }
            gpa = value;
        }
    }

    // Constructor for the Student class.
    // It uses ': base(id, name)' to call the constructor of the parent (Person) class.
    public Student(string id, string name, string major, double gpa) : base(id, name)
    {
        this.Major = major;
        this.Gpa = gpa; // This will use the property setter with validation.
    }

    // POLYMORPHISM: We 'override' the abstract GetDetails() method from the Person class.
    // This provides a specific implementation for the Student class.
    public override string GetDetails()
    {
        return $"ID: {Id}, Name: {Name}, Major: {Major}, GPA: {Gpa:F2}";
    }
}
// Person.cs

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// ABSTRACTION: This class is declared as 'abstract'. 
// You cannot create an instance of Person directly. It serves as a base class
// and defines a contract that all derived classes must follow.
public abstract class Person
{
    // ENCAPSULATION: Fields are 'private' to protect them from outside access.
    private string id;
    private string name;

    // Public properties provide controlled access to the private fields.
    public string Id { get => id; set => id = value; }
    public string Name { get => name; set => name = value; }

    // Constructor to initialize the Person object.
    public Person(string id, string name)
    {
        this.Id = id;
        this.Name = name;
    }

    // ABSTRACTION: This is an 'abstract' method. It has no implementation here.
    // Any class that inherits from Person *must* provide an implementation for this method.
    public abstract string GetDetails();
}
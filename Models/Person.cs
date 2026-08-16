using LearnMicrosoft.Enums;

namespace LearnMicrosoft.Models;

public abstract class Person
{
    public Guid Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public Gender Gender { get; set; }
}
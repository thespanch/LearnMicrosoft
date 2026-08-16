using LearnMicrosoft.Enums;

namespace LearnMicrosoft.Models;

public class Author : Person
{
    public Author(string firstName, string lastName, Gender gender)
    {
        Id = Guid.NewGuid();
        FirstName = firstName;
        LastName = lastName;
        Gender = gender;
    }
}
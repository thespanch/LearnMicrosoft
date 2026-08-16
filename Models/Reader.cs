using LearnMicrosoft.Enums;

namespace LearnMicrosoft.Models;

public class Reader : Person
{
    public Reader(string firstName, string lastName, Gender gender)
    {
        Id = Guid.NewGuid();
        FirstName = firstName;
        LastName = lastName;
        Gender = gender;
        
    }
}
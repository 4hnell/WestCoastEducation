namespace WestCoastEducation.Domain;

public abstract class Person : IPerson
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string SocialSecurityNumber { get; set; } = "";
    public Address Address { get; set; } = new();

    protected void CreatePerson(string firstName, string lastName)
    {
        FirstName = firstName;
        LastName = lastName;
    }

    public override string ToString()
    {
        return $"{FirstName} {LastName}";
    }
}

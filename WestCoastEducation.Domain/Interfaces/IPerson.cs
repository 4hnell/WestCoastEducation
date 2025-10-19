namespace WestCoastEducation.Domain;

public interface IPerson
{
    string FirstName { get; set; }
    string LastName { get; set; }
    string Phone { get; set; }
    string SocialSecurityNumber { get; set; }
    Address Address { get; set; }
}

namespace WestCoastEducation.Domain;

public class Student : Person
{
    public string SchoolID { get; } = GenerateSchoolID();

    public static Student CreateStudent(string firstName, string lastName)
    {
        Student student = new();
        student.CreatePerson(firstName, lastName);

        return student;
    }

    protected static string GenerateSchoolID()
    {
        Random rnd = new();
        string idNumber = rnd.Next(1000, 9999).ToString();
        return $"wcu{idNumber}";
    }

    public override string ToString()
    {
        return $"{base.ToString()} | SchoolID: {SchoolID}";
    }
}

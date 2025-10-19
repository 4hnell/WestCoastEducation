namespace WestCoastEducation.Domain;

public enum FacultyPosition
{
    Unknown = 0,
    ProgramDirector = 1,
    Administrator = 2
}

public class Faculty : Teacher
{
    public DateOnly HireDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);
    public FacultyPosition FacultyPosition { get; set; }

    public static Faculty CreateFaculty(
        string firstName, string lastName, string fieldOfStudy, FacultyPosition facultyPosition)
    {
        Faculty faculty = new();
        faculty.CreatePerson(firstName, lastName);
        faculty.FieldOfStudy = fieldOfStudy;
        faculty.FacultyPosition = facultyPosition;

        return faculty;
    }

    public override string ToString()
    {
        return $"{base.ToString()} | Position: {FacultyPosition}";
    }
}

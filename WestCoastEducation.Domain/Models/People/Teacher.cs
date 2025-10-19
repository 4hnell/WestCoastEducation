namespace WestCoastEducation.Domain;

public class Teacher : Student
{
    public string FieldOfStudy { get; set; } = "";
    public List<BaseCourse> Courses { get; set; } = [];

    public static Teacher CreateTeacher(string firstName, string lastName, string fieldOfStudy)
    {
        Teacher teacher = new();
        teacher.CreatePerson(firstName, lastName);
        teacher.FieldOfStudy = fieldOfStudy;

        return teacher;
    }

    public override string ToString()
    {
        return $"{base.ToString()} | Field of Study: {FieldOfStudy}";
    }
}

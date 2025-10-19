namespace WestCoastEducation.Domain;

public class SchoolRegister : IRegister
{
    public List<BaseCourse> Courses { get; set; } = [];
    public List<Person> People { get; set; } = [];

    public LiveCourse AddLiveCourse(string title, string subject, Location location)
    {
        var liveCourse = LiveCourse.CreateLiveCourse(title, subject, location);

        Courses.Add(liveCourse);

        return liveCourse;
    }

    public OnDemandCourse AddOnDemandCourse(string title, string subject, decimal price)
    {
        var onDemandCourse = OnDemandCourse.CreateOnDemandCourse(title, subject, price);

        Courses.Add(onDemandCourse);

        return onDemandCourse;
    }

    public Student AddStudent(string firstName, string lastName)
    {
        var student = Student.CreateStudent(firstName, lastName);

        People.Add(student);

        return student;
    }

    public Teacher AddTeacher(string firstName, string lastName, string fieldOfStudy)
    {
        var teacher = Teacher.CreateTeacher(firstName, lastName, fieldOfStudy);

        People.Add(teacher);

        return teacher;
    }

    public Faculty AddFaculty(
        string firstName, string lastName, string fieldOfStudy, FacultyPosition facultyPosition)
    {
        var faculty = Faculty.CreateFaculty(firstName, lastName, fieldOfStudy, facultyPosition);

        People.Add(faculty);

        return faculty;
    }

    public void AssignCourse(Person person, BaseCourse course)
    {
        if (person is Teacher teacher)
            teacher.Courses.Add(course);
    }
}

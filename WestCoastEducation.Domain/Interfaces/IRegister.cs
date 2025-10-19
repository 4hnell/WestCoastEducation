namespace WestCoastEducation.Domain;

public interface IRegister
{
    List<BaseCourse> Courses { get; set; }
    List<Person> People { get; set; }

    LiveCourse AddLiveCourse(string title, string subject, Location location);
    OnDemandCourse AddOnDemandCourse(string title, string subject, decimal price);
    Student AddStudent(string firstName, string lastName);
    Teacher AddTeacher(string firstName, string lastName, string fieldOfStudy);
    Faculty AddFaculty(
        string firstName, string lastName, string fieldOfStudy, FacultyPosition facultyPosition);
    void AssignCourse(Person person, BaseCourse course);
}

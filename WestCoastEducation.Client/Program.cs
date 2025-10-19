using WestCoastEducation.Application;
using WestCoastEducation.Domain;

namespace WestCoastEducation.Client;

class Program
{
    static void Main()
    {
        JsonService<BaseCourse> courseService =
            new($"{Environment.CurrentDirectory}/Data/courses.json");

        SchoolRegister sr = new();

        _ = sr.AddStudent("A", "A-son");
        _ = sr.AddStudent("B", "B-son");
        _ = sr.AddStudent("C", "C-son");
        var teacherA = sr.AddTeacher("D", "D-son", "Mathermatics");
        var teacherB = sr.AddTeacher("E", "E-son", "Biology");
        var facultyA = sr.AddFaculty("F", "F-son", "Data Science", (FacultyPosition)1);
        var facultyB = sr.AddFaculty("G", "G-son", "Physics", (FacultyPosition)2);
        var liveCourseA = sr.AddLiveCourse("Statistik A", "Mathematics", (Location)1);
        var liveCourseB = sr.AddLiveCourse("Avancerad Biologi", "Biology", (Location)2);
        var onDemandCourseA = sr.AddOnDemandCourse("Grundkurs i C", "Data Science", 200);
        var onDemandCourseB = sr.AddOnDemandCourse("Fysik 1", "Physics", 150);

        sr.AssignCourse(teacherA, liveCourseA);
        sr.AssignCourse(teacherA, onDemandCourseA);
        sr.AssignCourse(teacherB, liveCourseB);
        sr.AssignCourse(teacherB, onDemandCourseB);
        sr.AssignCourse(facultyA, liveCourseA);
        sr.AssignCourse(facultyA, liveCourseB);
        sr.AssignCourse(facultyB, onDemandCourseA);
        sr.AssignCourse(facultyB, onDemandCourseB);

        courseService.SaveData(sr.Courses);
        var coursesFromJson = courseService.GetData();

        Console.WriteLine("\n-----Visa alla personer-----\n");
        PersonDisplay.GetAll(sr.People);
        Console.WriteLine("\n-----Visa studenter-----\n");
        PersonDisplay.GetStudents(sr.People);
        Console.WriteLine("\n-----Visa lärare-----\n");
        PersonDisplay.GetTeachers(sr.People);
        Console.WriteLine("\n-----Visa admins och utb. ledare-----\n");
        PersonDisplay.GetFaculty(sr.People);
        Console.WriteLine("\n-----Visa kurser (lästa till och hämtade från Json)-----\n");
        CourseDisplay.GetAll(coursesFromJson);
        Console.WriteLine("\n-----Visa Live-kurser-----\n");
        CourseDisplay.GetLive(coursesFromJson);
        Console.WriteLine("\n-----Visa On-Demand-kurser-----\n");
        CourseDisplay.GetOnDemand(coursesFromJson);
        Console.WriteLine("\n-----Visa en specifik anställds kurser-----\n");
        PersonDisplay.GetEmployeeInfo(facultyA);
        Console.WriteLine("\n-----Visa alla anställdas kurser-----\n");
        PersonDisplay.GetAllEmployeeInfo(sr.People);
    }
}

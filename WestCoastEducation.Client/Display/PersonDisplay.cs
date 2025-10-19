using WestCoastEducation.Domain;

namespace WestCoastEducation.Client;

public static class PersonDisplay
{
    public static void GetAll(List<Person> people)
    {
        foreach (var person in people)
        {
            Console.WriteLine(person);
        }
    }

    public static void GetEmployeeInfo(Person person)
    {
        if (person is Teacher teacher)
        {
            if (teacher.Courses.Count != 0)
            {
                if (teacher is Faculty faculty)
                {
                    Console.WriteLine($"Courses managed by " +
                        $"{faculty.FirstName} {faculty.LastName} ({faculty.FacultyPosition}):");
                }
                else
                {
                    Console.WriteLine($"Courses lead by " +
                        $"{teacher.FirstName} {teacher.LastName} (Teacher):");
                }

                foreach (var course in teacher.Courses)
                {
                    Console.WriteLine($"\t{course}");
                }
            }
            else
            {
                Console.WriteLine($"{teacher.FirstName} {teacher.LastName} " +
                    "is not currently in charge of any courses.");
            }
        }
    }

    public static void GetAllEmployeeInfo(List<Person> people)
    {
        foreach (var person in people)
        {
            GetEmployeeInfo(person);
        }
    }

    public static void GetStudents(List<Person> people) => GetType(people, typeof(Student));

    public static void GetTeachers(List<Person> people) => GetType(people, typeof(Teacher));

    public static void GetFaculty(List<Person> people) => GetType(people, typeof(Faculty));

    public static void GetType(List<Person> people, Type type)
    {
        foreach (var person in people)
        {
            if (person.GetType() == type)
            {
                Console.WriteLine(person);
            }
        }
    }
}

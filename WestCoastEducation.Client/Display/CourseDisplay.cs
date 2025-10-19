using WestCoastEducation.Domain;

namespace WestCoastEducation.Client;

public static class CourseDisplay
{
    public static void GetAll(List<BaseCourse> courses)
    {
        foreach (var course in courses)
        {
            Console.WriteLine(course);
        }
    }

    public static void GetLive(List<BaseCourse> courses) => GetType(courses, typeof(LiveCourse));

    public static void GetOnDemand(List<BaseCourse> courses) =>
        GetType(courses, typeof(OnDemandCourse));

    public static void GetType(List<BaseCourse> courses, Type type)
    {
        foreach (var course in courses)
        {
            if (course.GetType() == type)
            {
                Console.WriteLine(course);
            }
        }
    }
}

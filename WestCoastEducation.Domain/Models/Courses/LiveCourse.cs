namespace WestCoastEducation.Domain;

public enum Location
{
    Unknown = 0,
    Campus = 1,
    Remote = 2
}

public class LiveCourse : BaseCourse
{
    public Location Location { get; set; }
    public DateOnly StartDate { get; set; } = DateOnly.FromDateTime(DateTime.Now.AddMonths(1));
    public DateOnly EndDate { get; set; } = DateOnly.FromDateTime(DateTime.Now.AddMonths(3));

    public static LiveCourse CreateLiveCourse(string title, string subject, Location location)
    {
        LiveCourse course = new();
        course.CreateBaseCourse(title, subject);
        course.Location = location;

        return course;
    }

    public override string ToString()
    {
        return $"{base.ToString()} | Location: {Location}";
    }
}

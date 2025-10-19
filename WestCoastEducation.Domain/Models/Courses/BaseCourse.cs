namespace WestCoastEducation.Domain;

public abstract class BaseCourse : ICourse
{
    public string CourseID { get; } = GenerateCourseID();
    public string Title { get; set; } = "";
    public string Subject { get; set; } = "";
    public string Description { get; set; } = "";
    public int Duration { get; set; }

    protected void CreateBaseCourse(string title, string subject)
    {
        Title = title;
        Subject = subject;
    }

    protected static string GenerateCourseID()
    {
        Random rnd = new();
        string idNumber = rnd.Next(1000, 9999).ToString();
        return $"cid{idNumber}";
    }

    public override string ToString()
    {
        return $"{Title} | Subject: {Subject}";
    }
}

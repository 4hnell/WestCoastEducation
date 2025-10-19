namespace WestCoastEducation.Domain;

public interface ICourse
{
    string CourseID { get; }
    string Title { get; set; }
    string Subject { get; set; }
    int Duration { get; set; }
    string Description { get; set; }
}

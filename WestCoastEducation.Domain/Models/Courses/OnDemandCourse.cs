namespace WestCoastEducation.Domain;

public class OnDemandCourse : BaseCourse
{
    public decimal Price { get; set; }

    public static OnDemandCourse CreateOnDemandCourse(string title, string subject, decimal price)
    {
        OnDemandCourse course = new();
        course.CreateBaseCourse(title, subject);
        course.Price = price;

        return course;
    }

    public override string ToString()
    {
        return $"{base.ToString()} | Price: ${Price}";
    }
}

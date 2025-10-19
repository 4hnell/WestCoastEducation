using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

using WestCoastEducation.Domain;

namespace WestCoastEducation.Application;

public class JsonOptions
{
    public static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        TypeInfoResolver = new DefaultJsonTypeInfoResolver
        {
            Modifiers =
            {
                typeInfo =>
                {
                    if (typeInfo.Type == typeof(BaseCourse))
                    {
                        typeInfo.PolymorphismOptions = new JsonPolymorphismOptions
                        {
                            TypeDiscriminatorPropertyName = "courseType",
                            DerivedTypes =
                            {
                                new JsonDerivedType(typeof(LiveCourse), "Live"),
                                new JsonDerivedType(typeof(OnDemandCourse), "On-Demand")
                            }
                        };
                    }
                }
            }
        }
    };
}
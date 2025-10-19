using System.Text.Json;

using WestCoastEducation.Persistence;

namespace WestCoastEducation.Application;

public class JsonService<T>(string path) : IService<T>
{
    private readonly string _path = path;
    private readonly Storage _storage = new();

    public void SaveData(List<T> data)
    {
        var json = JsonSerializer.Serialize(data, JsonOptions.SerializerOptions);
        _storage.Write(_path, json);
    }

    public List<T> GetData()
    {
        var json = _storage.Read(_path);

        var data = JsonSerializer.Deserialize<List<T>>(json, JsonOptions.SerializerOptions);

        return data ?? [];
    }
}

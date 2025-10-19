namespace WestCoastEducation.Persistence;

public class Storage : IStorage
{
    public void Write(string path, string data)
    {
        File.WriteAllText(path, data);
    }
    public string Read(string path)
    {
        return File.ReadAllText(path);
    }
}

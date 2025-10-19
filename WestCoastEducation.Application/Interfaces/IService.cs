namespace WestCoastEducation.Application;

public interface IService<T>
{
    void SaveData(List<T> data);
    List<T> GetData();
}

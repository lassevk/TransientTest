namespace TransientTest;

public interface IMain
{
    void Test();
}

public class Main : IMain
{
    private readonly ISub _s1;
    private readonly ISub _s2;

    public Main(ISub s1, ISub s2)
    {
        _s1 = s1;
        _s2 = s2;
    }
    
    public void Test()
    {
        Console.WriteLine($"{_s1.Id}, {_s2.Id}");
    }
}
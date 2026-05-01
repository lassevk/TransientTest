namespace TransientTest;

public interface ISub
{
    int Id { get; }
}

public class Sub : ISub
{
    private static int _id = 0;
    
    public Sub()
    {
        Id = _id++;
    }
    
    public int Id { get; }
}
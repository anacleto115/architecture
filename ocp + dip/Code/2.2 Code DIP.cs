public interface ICodesRepository
{
    int save(string data);
}

public class CodesRepository : ICodesRepository
{
    public int save(string data)
    {
        var id = 0;
        // Insert data into database and extract Id
        return id;
    }
}

public class CodesService
{
    protected ICodesRepository? repository = null;

    public CodesService(ICodesRepository repository)
    {
        this.repository = repository;
    }

    public int save(string url)
    {
        var result = "";
        return repository!.save(result);
    }
}
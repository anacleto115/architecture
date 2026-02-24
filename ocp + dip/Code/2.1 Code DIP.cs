public class CodesRepository 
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
    protected CodesRepository? repository = null;

    public CodesService(CodesRepository repository)
    {
        this.repository = repository;
    }

    public int save(string url)
    {
        var result = "";
        return repository!.save(result);
    }
}
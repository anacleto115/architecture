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

public interface IAnalizersApp
{
    string execute(string url);
}

public class CodeQLAnalizer : IAnalizersApp
{
    protected string build(string url)
    {
        return "";
    }

    public string execute(string url)
    {
        var results = "";
        var command = this.build(url);
        // Execute command
        return results;
    }
}

public class OllamaAnalizer : IAnalizersApp
{
    protected string download(string url)
    {
        // git clone url
        return "code";
    }

    protected string build(string url)
    {
        var conditions = "???";
        var code = this.download(url);
        return conditions + code;
    }

    public string execute(string url)
    {
        var results = "";
        var command = this.build(url);
        // Execute command
        return results;
    }
}

public interface ICodesService
{
    int save(string url);
}

public class CodesService : ICodesService
{
    protected ICodesRepository? repository = null;
    protected List<IAnalizersApp>? analizers;

    public CodesService(ICodesRepository repository)
    {
        this.repository = repository;
    }

    public int save(string url)
    {
        var result = "";
        // Fill analizers or call them by D.I.
        foreach (var item in analizers!)
            result += item.execute(url);
        return repository!.save(result);
    }
}
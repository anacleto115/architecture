// Domain -------------------------------------
public class Codes
{
    public int Id { get; set; }
    public string? Url { get; set; }
    public string? Content { get; set; }
    public DateTime? Created { get; set; }

    public List<CodeResults>? CodeResults;
}

public class CodeResults
{
    public int Id { get; set; }
    public int Code { get; set; }
    public string? Analizer { get; set; }
    public string? Content { get; set; }
    public string? Description { get; set; }
    public DateTime? Created { get; set; }

    public Codes? _Code { get; set; }
}

// Infra. -------------------------------------
public interface ICodesRepository
{
    Codes save(Codes entity);
}

public class CodesRepository : ICodesRepository
{
    public Codes save(Codes entity)
    {
        var id = 0;
        // Insert data into database and extract Id
        entity.Id = id;
        return entity;
    }
}

// Servi. -------------------------------------
public interface ICodesService
{
    Codes save(Codes entity);
}

public class CodesService : ICodesService
{
    protected ICodesRepository? repository = null;
    protected List<IAnalizersApp>? analizers;

    public CodesService(ICodesRepository repository)
    {
        this.repository = repository;
    }

    public Codes save(Codes entity)
    {
        // Fill analizers or call them by D.I.
        foreach (var item in analizers!)
            item.execute(entity);
        return repository!.save(entity);
    }
}

// Application - Sub Level
public interface IAnalizersApp
{
    Codes execute(Codes entity);
}

public class CodeQLAnalizer : IAnalizersApp
{
    protected string build(string url)
    {
        return "";
    }

    public Codes execute(Codes entity)
    {
        var results = "";
        var command = this.build(entity.Url!);
        // Execute command
        entity.CodeResults!.Add(new CodeResults() 
        { 
            Content = command,
            Description = results,
            Analizer = "CodeQL",
            Created = DateTime.Now,
        });
        return entity;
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

    public Codes execute(Codes entity)
    {
        var results = "";
        var command = this.build(entity.Url!);
        // Execute command
        entity.CodeResults!.Add(new CodeResults()
        {
            Description = results,
            Analizer = "Ollama",
            Created = DateTime.Now,
        });
        return entity;
    }
}

// Contr. -------------------------------------
public class CodesController
{
    protected ICodesService? service = null;

    public CodesController(ICodesService service)
    {
        this.service = service;
    }

    public Codes save(Codes entity)
    {
        entity.Created = DateTime.Now;
        return service!.save(entity);
    }
}

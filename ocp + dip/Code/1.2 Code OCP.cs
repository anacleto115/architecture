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

//..............
public class SonarQubeAnalizer : IAnalizersApp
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

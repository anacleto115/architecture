public interface IDownloader
{
    string execute(string url);
}

public class OllamaAnalizer : IAnalizersApp
{
    protected IDownloader? downloader = null;

    public OllamaAnalizer(IDownloader downloader)
    {
        this.downloader = downloader;
    }

    protected string build(string url)
    {
        var conditions = "???";
        var code = this.downloader!.execute(url);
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
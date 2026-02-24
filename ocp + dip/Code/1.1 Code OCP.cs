public class AnalizeCode
{
    public string execute(string client, string url)
    {
        var conditions = "";
        if (client == "CodeQL")
            return "";
        else if (client == "Ollama")
        {
            // Download code
            return "???";
        }
        //...
        else if (client == "SonarQube")
            return "";
        return this.check(client, url, conditions);
    }

    private string check(string client, string url, string conditions)
    {
        // Process
        return string.Empty;
    }
}

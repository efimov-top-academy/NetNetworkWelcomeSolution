using Spectre.Console;
using System.Net;

using (HttpListener server = new HttpListener())
{
    try
    {
        int port = 5000;
        string path = "/api/";
        string prefixUri = "http://" + IPAddress.Loopback.ToString() + ":" + port + path;

        server.Prefixes.Add(prefixUri);

        AnsiConsole.MarkupLine($"Server [cyan]{server.Prefixes.First()}[/] created");

        server.Start();
        AnsiConsole.MarkupLine($"Server [cyan]{server.Prefixes.First()}[/] started");
    }
    catch (Exception ex)
    {
        AnsiConsole.MarkupLine($"[red]{ex.Message}[/]");
    }

}


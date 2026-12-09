using Spectre.Console;
using System.Net;
using System.Text;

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


        while(true)
        {
            var clientContext = await server.GetContextAsync();
            AnsiConsole.MarkupLine($"Server [cyan]{server.Prefixes.First()}[/] receive request from client");

            var request = clientContext.Request;

            AnsiConsole.MarkupLine($"Server EndPoint [green]{ request.LocalEndPoint }[/] ");
            AnsiConsole.MarkupLine($"Client EndPoint [green]{ request.RemoteEndPoint }[/] ");
            AnsiConsole.MarkupLine($"Client Url [green]{ request.Url }[/] ");
            AnsiConsole.MarkupLine($"Client Method [green]{ request.HttpMethod }[/] ");

            byte[] requestBodyBuffer = new byte[request.ContentLength64];
            var body = await request.InputStream.ReadAsync(requestBodyBuffer);
            string requestBody = Encoding.UTF8.GetString(requestBodyBuffer);

            AnsiConsole.MarkupLine($"Client Content [green]{ requestBody }[/] ");


            var response = clientContext.Response;
            var user = clientContext.User;

            string responseText =
                @"<!DOCTYPE html>
<html>
     <head>
        <meta charset='utf8' />
        <title>Http Listener</title>
    </head>
    <body>
        <h2>Hello from Http Listener</h2>
    <body>
</html>";
            byte[] responseBuffer = Encoding.UTF8.GetBytes(responseText);
            response.ContentLength64 = responseBuffer.Length;
            using Stream responseOutput = response.OutputStream;
            await responseOutput.WriteAsync(responseBuffer);
            await responseOutput.FlushAsync();

            AnsiConsole.MarkupLine($"Server [cyan]{server.Prefixes.First()}[/] responded to client");
        }
    }
    catch (Exception ex)
    {
        AnsiConsole.MarkupLine($"[red]{ex.Message}[/]");
    }

}
// Web Api Server

using NetNetworkDataLibrary;
using Spectre.Console;
using System.Net;
using System.Text;
using System.Text.Json;

int port = 7000;
string localUri = $"http://{IPAddress.Loopback}:{port}/";

string apiPath = "";

using HttpListener server = new();
server.Prefixes.Add($"{localUri}");
server.Start();
AnsiConsole.MarkupLine($"[green]Server[/] started");

while(true)
{
    var clientContext = await server.GetContextAsync();
    AnsiConsole.MarkupLine($"[green1]Client[/] accepted");
    var request = clientContext.Request;
    var response = clientContext.Response;

    string? code = request.Headers["code"];
    AnsiConsole.MarkupLine($"[magenta]Client code[/] {code}");

    switch (code)
    {
        case "json":
            Employee employee = new()
            {
                Name = "Bobby",
                BirthDate = new(1985, 6, 20),
                Salary = 120000M
            };

            byte[] buffer = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(employee));
            response.ContentLength64 = buffer.Length;

            await response.OutputStream.WriteAsync(buffer);
            await response.OutputStream.FlushAsync();

            break;

    }

    

}



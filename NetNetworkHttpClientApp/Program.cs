using Spectre.Console;
using System.Net;

//HttpClient httpClient = new HttpClient();
//HttpListener httpListener = new HttpListener();
//HttpMethod httpMethod = HttpMethod.Get;
//HttpStatusCode httpStatusCode = HttpStatusCode.OK;

using HttpClient client = new HttpClient();

using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "https://tul.klinikaexpert.ru");

//using HttpResponseMessage response = await client.SendAsync(request);
using HttpResponseMessage response = await client.GetAsync("https://tul.klinikaexpert.ru");

AnsiConsole.MarkupLine($"Response info:");
AnsiConsole.MarkupLine($"\tStatus: [lightgreen]{response.StatusCode}[/]");
AnsiConsole.MarkupLine($"\tHeaders:");

foreach (var header in response.Headers)
{
    AnsiConsole.MarkupLine($"\t[cyan]{header.Key}[/]");
    foreach (var value in header.Value)
        AnsiConsole.MarkupLine($"\t\t[lightgreen]{value}[/]");
}

//Console.WriteLine(await response.Content.ReadAsStringAsync());

var content = await client.GetStringAsync("https://tul.klinikaexpert.ru");

Console.WriteLine(content);

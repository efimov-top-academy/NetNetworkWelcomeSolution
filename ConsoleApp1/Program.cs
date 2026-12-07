using Spectre.Console;

using HttpClient client = new HttpClient();

using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "https://tula.top-academy.ru");

using HttpResponseMessage response = await client.SendAsync(request);

AnsiConsole.MarkupLine($"Response info:");
AnsiConsole.MarkupLine($"\tStatus: [lightgreen]{response.StatusCode}[/]");
AnsiConsole.MarkupLine($"\tHeaders:");

foreach (var header in response.Headers)
{
    AnsiConsole.MarkupLine($"\t[cyan]{header.Key}[/]");
    foreach (var value in header.Value)
        AnsiConsole.MarkupLine($"\t\t[lightgreen]{value}[/]");
}

Console.WriteLine(await response.Content.ReadAsStringAsync());

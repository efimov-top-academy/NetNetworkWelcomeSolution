using NetNetworkDataLibrary;
using Spectre.Console;
using System.Net;
using System.Net.Http.Json;

int port = 5000;
string path = "/api/";
string requestUri = "http://" + IPAddress.Loopback.ToString() + ":" + port + path;

using (HttpClient client = new HttpClient())
{
    try
    {
        using HttpRequestMessage request = new(HttpMethod.Get, requestUri);
        HttpResponseMessage response = await client.SendAsync(request);

        AnsiConsole.MarkupLine($"Client send request to server [cyan]{ client.BaseAddress }[/] ");
        AnsiConsole.MarkupLine($"Server Response Status Code [cyan]{ response.StatusCode }[/] ");
        AnsiConsole.MarkupLine($"Server Response Content [cyan]{ await response.Content.ReadAsStringAsync() }[/] ");

        string requestEmplyeeJson = requestUri + "employee.json/";
        
        Employee? employee = await client.GetFromJsonAsync<Employee>(requestEmplyeeJson);
    }
    catch(Exception ex)
    {
        AnsiConsole.MarkupLine($"[red]{ex.Message}[/]");
    }
}


using System.Net;
using Spectre.Console;
using System.Text.Json;

string weatherApiString = @"https://api.weatherapi.com/v1/current.json?key=26d8698dd8874259b1895558250212";
string city = "Tula";

string request = weatherApiString + "&q=" + city;

using(HttpClient client = new HttpClient())
{
    try
    {
        using var response = await client.GetAsync(request);
        if(response.StatusCode == HttpStatusCode.OK)
        {
            var responseString = await response.Content.ReadAsStringAsync();
            using JsonDocument json = JsonDocument.Parse(responseString);
            
            JsonElement root = json.RootElement;
            JsonElement location = root.GetProperty("location");

            Table locationTable = new Table().AddColumns("Key", "Value");

            foreach (var item in location.EnumerateObject())
                locationTable.AddRow(item.Name, item.Value.ToString());
            AnsiConsole.Write(locationTable);

            JsonElement current = root.GetProperty("current");
            
        }
    }
    catch(Exception ex)
    {
        AnsiConsole.MarkupLine($"[red]Exception:[/] {ex.Message}");
    }
}
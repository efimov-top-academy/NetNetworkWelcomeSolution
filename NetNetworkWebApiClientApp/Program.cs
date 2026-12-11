// Web Api Client

using NetNetworkDataLibrary;
using Spectre.Console;
using System.Net;
using System.Net.Http.Json;


string localUri = $"";
using HttpClient client = new();

string[] menu = new string[]
{
    "Show All Employees",
    "Show One Employee",
    "Add New Employee",
    "Update Employee",
    "Delete Employee",
    "Exit"
};

while(true)
{
    AnsiConsole.Clear();
    var menuPrompt = new SelectionPrompt<string>()
        .Title("Main Menu")
        .AddChoices(menu);
    var selectedItem = AnsiConsole.Prompt(menuPrompt);

    if (selectedItem.ToLower() == "exit")
        break;
}



async Task<List<Employee>?> GetAllEmployees()
{
    return await client.GetFromJsonAsync<List<Employee>>(localUri);
}

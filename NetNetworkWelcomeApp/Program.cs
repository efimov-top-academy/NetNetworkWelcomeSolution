using Spectre.Console;
using System.Net;


var yandexHosts = await Dns.GetHostEntryAsync("yandex.ru");
AnsiConsole.MarkupLine($"Host Name: [lightgreen]{yandexHosts.HostName}[/]");
foreach(var host in yandexHosts.AddressList)
    AnsiConsole.MarkupLine($"\tHost Address: [lightgreen]{host}[/]");

var localHostName = Dns.GetHostName();
var localHostEntry = await Dns.GetHostEntryAsync(localHostName);

AnsiConsole.MarkupLine($"Local Host Name: [lightgreen]{localHostName}[/]");
AnsiConsole.MarkupLine($"Local Host Entry: [lightgreen]{localHostEntry}[/]");
foreach (var host in localHostEntry.AddressList)
    AnsiConsole.MarkupLine($"\tHost Address: [lightgreen]{host}[/]");




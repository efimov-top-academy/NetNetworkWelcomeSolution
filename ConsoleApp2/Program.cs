using System.Net;

HttpClient httpClient = new HttpClient();
HttpListener httpListener = new HttpListener();
HttpMethod httpMethod = HttpMethod.Get;
HttpStatusCode httpStatusCode = HttpStatusCode.OK;

using HttpClient client = new HttpClient();

using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "https://tul.klinikaexpert.ru");

//using HttpResponseMessage response = await client.SendAsync(request);
using HttpResponseMessage response = await client.GetAsync("https://tul.klinikaexpert.ru");

Console.WriteLine($"Response info:");
Console.WriteLine($"\tStatus: {response.StatusCode}");
Console.WriteLine($"\tHeaders:");

foreach (var header in response.Headers)
{
    Console.WriteLine($"\t{header.Key}");
    foreach (var value in header.Value)
        Console.WriteLine($"\t\t{value}");
}

//Console.WriteLine(await response.Content.ReadAsStringAsync());

var content = await client.GetStringAsync("https://tul.klinikaexpert.ru");

Console.WriteLine(content);
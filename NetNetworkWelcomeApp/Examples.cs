using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace NetNetworkWelcomeApp
{
    public static class Examples
    {
        public static void IPAdressesExample()
        {
            // 127.0.0.1

            IPAddress localAddressOne = new IPAddress(new byte[] { 127, 0, 0, 1 });
            Console.WriteLine(localAddressOne);

            IPAddress localAddressTwo = new IPAddress(0x0100007F);
            Console.WriteLine(localAddressTwo);

            IPAddress localAddressThree = IPAddress.Parse("127.0.0.1");
            Console.WriteLine(localAddressThree);

            IPAddress.TryParse("127.0.0.1", out IPAddress? localAddressFore);
            Console.WriteLine(localAddressFore);

            IPAddress localAddressFive = IPAddress.Loopback;
            Console.WriteLine(localAddressFive);


            AddressFamily familyIPv4 = AddressFamily.InterNetwork;
            AddressFamily familyIPv6 = AddressFamily.InterNetworkV6;

            IPEndPoint endPoint = new IPEndPoint(localAddressOne, 5000);
        }

        public static void UriExample()
        {
            // URI, URL
            // https://yandex.ru

            string uriStr = "https://userbob:qwerty@city.mysite.com:5500/folder_one/folder_two/file.dat?key_one=value_one&key_two=value_two#part_finish";

            Uri uri = new Uri(uriStr);

            AnsiConsole.MarkupLine($"Absolute URI: [lightgreen]{uri.AbsoluteUri}[/]");
            AnsiConsole.MarkupLine($"Is Absolute URI: [lightgreen]{uri.IsAbsoluteUri}[/]");

            AnsiConsole.MarkupLine($"Scheme: [lightgreen]{uri.Scheme}[/]");

            AnsiConsole.MarkupLine($"User Info: [lightgreen]{uri.UserInfo}[/]");

            AnsiConsole.MarkupLine($"Host: [lightgreen]{uri.Host}[/]");
            AnsiConsole.MarkupLine($"Port: [lightgreen]{uri.Port}[/]");
            AnsiConsole.MarkupLine($"Default Port: [lightgreen]{uri.IsDefaultPort}[/]");

            AnsiConsole.MarkupLine($"Path And Query: [lightgreen]{uri.PathAndQuery}[/]");

            AnsiConsole.MarkupLine($"Path: [lightgreen]{uri.AbsolutePath}[/]");
            var pathSemegments = uri.Segments;
            AnsiConsole.MarkupLine($"Segments:");
            foreach (var line in pathSemegments)
                AnsiConsole.MarkupLine($"\t[lightgreen]{line}[/]");

            AnsiConsole.MarkupLine($"Is File: [lightgreen]{uri.IsFile}[/]");
            AnsiConsole.MarkupLine($"Query String: [lightgreen]{uri.Query}[/]");

            AnsiConsole.MarkupLine($"Fragment: [lightgreen]{uri.Fragment}[/]");
        }
    }
}

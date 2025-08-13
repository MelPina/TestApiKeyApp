using System;
using System.Net.Http;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        using var client = new HttpClient();
        var url = "http://3.80.223.142:3001/api/public/entradas-contables?fechaInicio=2024-01-01&fechaFin=2024-12-31&cuenta_Id=3";
        var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Add("x-api-key", "ak_live_961bea0d3b66b4e10ba6ed563cfe430921fe2bf11ee29191");
        
        var response = await client.SendAsync(request);
        var content = await response.Content.ReadAsStringAsync();

        Console.WriteLine($"Status: {response.StatusCode}");
        Console.WriteLine("Content:");
        Console.WriteLine(content);
    }
}

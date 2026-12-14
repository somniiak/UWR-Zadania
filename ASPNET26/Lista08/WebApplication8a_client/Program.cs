using System.Text;
using System.Text.Json;

namespace WebApplication8a_client;

internal static class Program
{
    private static HttpClient _client = new()
    {
        BaseAddress = new Uri("http://localhost:5127")
    };

    private static async Task Main(string[] args)
    {
        await Get();
        await Post();
        
        Console.ReadLine();
    }

    private static async Task Get()
    {
        var responseString = await _client.GetStringAsync("/people");
        
        Console.WriteLine($"GET: {responseString}");
    }

    private static async Task Post()
    {
        var model = new { FirstName = "Marian", LastName = "Paździoch" };

        var request = JsonSerializer.Serialize(model);
        
        var content = new StringContent(
            request, Encoding.UTF8, "application/json");
        
        var response = await _client.PostAsync("/people", content);
        
        var responseString = await response.Content.ReadAsStringAsync();
        
        Console.WriteLine($"POST: {responseString}");
    }
}

using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

var client = new HttpClient();

//cargar la api key
var apiKey = Environment.GetEnvironmentVariable("GROQ_API_KEY");

//validador
if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.WriteLine("No se encontro ninguna apiKey");
    return;
}

string ms = Console.ReadLine();

client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

var payload = new
{
    model = "openai/gpt-oss-20b",

    //mensaje
    messages = new[]
    {
        new { role = "user" , content = ms }
    },
   

};

using var response = await client.PostAsJsonAsync("https://api.groq.com/openai/v1/chat/completions", payload);


var r = await response.Content.ReadAsStringAsync();
Console.WriteLine(r);

//ahora la misma respueta 
using JsonDocument doc = JsonDocument.Parse(r);
JsonElement e = doc.RootElement;

string? men = e.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();
Console.WriteLine(men);
using OrquestadadorAI_AppDesktop.Domain;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace OrquestadadorAI_AppDesktop.Infrastructure
{
    public class GroqClient() : IAIProvider
    {
        //Campos
        private HttpClient _Client = new HttpClient();
        private string _Model { get; set; }

        public GroqClient(string modelo,string apiKey): this()
        {
            _Model = modelo;
            _Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        }

        public async Task<string> sessionMessagesAssync(List<ChatMessage> messages)
        {

            var payload = new { model = _Model, messages };

            var response = await _Client.PostAsJsonAsync("https://api.groq.com/openai/v1/chat/completions", payload);

            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStreamAsync();

            JsonDocument doc = JsonDocument.Parse(json);
            JsonElement elementos = doc.RootElement;

            //ahora si los lee en el formato esperado osea strig ya no como una linea de json
            var mensaje = elementos.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();
            return mensaje;     




        }









    }
}

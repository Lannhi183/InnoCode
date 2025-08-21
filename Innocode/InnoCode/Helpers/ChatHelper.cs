using Newtonsoft.Json;
using System.Net.Http.Headers;

namespace InnoCode.Helpers
{
    public class ChatHelper
    {
        private readonly string _apiKey;

        public ChatHelper(string apiKey)
        {
            _apiKey = apiKey;
        }

        public async Task<string> GetChatResponseAsync(string prompt, string model = "gpt-3.5-turbo-16k", int maxTokens = 200)
        {
            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);

                var requestBody = new
                {
                    model = model,
                    messages = new[]
                    {
                        new { role = "user", content = prompt }
                    },
                    max_tokens = maxTokens
                };

                var response = await httpClient.PostAsJsonAsync("https://api.openai.com/v1/chat/completions", requestBody);
                response.EnsureSuccessStatusCode();

                var responseBody = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<OpenAIResponse>(responseBody);

                if (result?.Choices == null || !result.Choices.Any())
                {
                    return string.Empty;
                }

                return result.Choices.First().Message.Content.Trim();
            }
        }
    }

    public class OpenAIResponse
    {
        public List<Choice> Choices { get; set; } = new List<Choice>();
    }

    public class Choice
    {
        public Message Message { get; set; } = new Message();
    }

    public class Message
    {
        public string Role { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }
}
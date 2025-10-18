using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Application.Services
{
    public class NotificationSender
    {
        private readonly HttpClient _httpClient;

        public NotificationSender(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task SendNotificationAsync(int userId, string title, string message)
        {
            var dto = new
            {
                dto = new
                {
                    UserId = userId.ToString(), // Must be string
                    Title = title,
                    Message = message,
                    Type = "Appointment"
                }
            };

            var json = JsonSerializer.Serialize(dto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("https://localhost:7059/api/Notifications", content);

            var respContent = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"Notification API returned {response.StatusCode}: {respContent}");
            }
        }

    }
}

using System.Net.Http.Json;
using Shared.DTOs;

namespace BankClient.Services
{
    public class AppointmentService
    {
        private readonly HttpClient _http;

        public AppointmentService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<AppointmentDto>> GetAppointmentsAsync()
        {
            return await _http.GetFromJsonAsync<List<AppointmentDto>>("appointment") ?? new List<AppointmentDto>();
        }

        public async Task<AppointmentDto?> AddAppointmentAsync(AppointmentDto dto)
        {
            var response = await _http.PostAsJsonAsync("appointment", dto);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<AppointmentDto>();
        }

        public async Task DeleteAppointmentAsync(int customerId, DateTime startTime)
        {
            var response = await _http.DeleteAsync($"appointment/{customerId}?startTime={startTime:o}");
            response.EnsureSuccessStatusCode();
        }
    }
}


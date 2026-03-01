using System.Net.Http.Json;
using AssetManagementERP.Models;
using Microsoft.Extensions.Configuration;

namespace AssetManagementERP.Services
{
    public class ExternalApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public ExternalApiService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        /// <summary>
        /// Send email via external email API
        /// </summary>
        public async Task<bool> SendEmailAsync(EmailRequest emailRequest)
        {
            try
            {
                var apiKey = _configuration.GetValue<string>("EmailApi:ApiKey");
                var apiEndpoint = _configuration.GetValue<string>("EmailApi:Endpoint") ?? "https://api.example.com/send";

                _httpClient.DefaultRequestHeaders.Authorization = 
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);

                var response = await _httpClient.PostAsJsonAsync(apiEndpoint, emailRequest);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Email API Error: {ex.Message}");
                return false;
            }
        }
    }
}
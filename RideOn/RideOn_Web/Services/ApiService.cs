using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace RideOn_Web.Services
{
    public class ApiService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ApiService(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory;
            _httpContextAccessor = httpContextAccessor;
        }

        private HttpClient GetClient()
        {
            var client = _httpClientFactory.CreateClient("RideOnApi");
            
            // Get token from cookie
            var token = _httpContextAccessor.HttpContext?.Request.Cookies["RideOnJWT"];
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            
            return client;
        }

        public async Task<HttpResponseMessage> PostAsync(string url, object data)
        {
            var client = GetClient();
            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            return await client.PostAsync(url, content);
        }

        public async Task<HttpResponseMessage> GetAsync(string url)
        {
            var client = GetClient();
            return await client.GetAsync(url);
        }
    }
}

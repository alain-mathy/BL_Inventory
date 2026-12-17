using BL_Inventory.Shared.Interfaces;
using System.Net.Http.Json;

namespace BL_Inventory.Client.Services
{
    public class ClientAuthService : IAuthService
    {
        private readonly HttpClient _httpClient;

        public ClientAuthService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task LogoutAsync()
        {
            await _httpClient.PostAsync("api/auth/logout", null);
        }

    }

}

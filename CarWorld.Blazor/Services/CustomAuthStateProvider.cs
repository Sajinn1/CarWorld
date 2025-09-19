using Blazored.SessionStorage;
using Microsoft.AspNetCore.Components.Authorization;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;

namespace CarWorld.Blazor.Services
{
    public class CustomAuthStateProvider : AuthenticationStateProvider
    {
        private readonly ISessionStorageService _sessionStorage;
        private readonly HttpClient _httpClient;

        public CustomAuthStateProvider(ISessionStorageService sessionStorage, HttpClient httpClient)
        {
            _sessionStorage = sessionStorage;
            _httpClient = httpClient;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            var token = await _sessionStorage.GetItemAsync<string>("authToken");

            if (string.IsNullOrWhiteSpace(token))
            {
                return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
            }

            var handler = new JwtSecurityTokenHandler();
            JwtSecurityToken jwtToken;

            try
            {
                jwtToken = handler.ReadJwtToken(token);
            }
            catch
            {
                // If parsing fails, force logout
                await _sessionStorage.RemoveItemAsync("authToken");
                return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
            }

            // Check expiry
            if (jwtToken.ValidTo < DateTime.UtcNow)
            {
                // Token expired → try refresh
                var refreshedToken = await RefreshAccessTokenAsync();
                if (string.IsNullOrEmpty(refreshedToken))
                {
                    // Couldn’t refresh, logout
                    await _sessionStorage.RemoveItemAsync("authToken");
                    return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
                }

                token = refreshedToken;
            }

            // Set Authorization header for HttpClient
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var identity = new ClaimsIdentity(jwtToken.Claims, "jwtAuth");
            var user = new ClaimsPrincipal(identity);

            return new AuthenticationState(user);
        }

        private async Task<string?> RefreshAccessTokenAsync()
        {
            try
            {
                var response = await _httpClient.PostAsync("api/auth/refresh", null);

                if (!response.IsSuccessStatusCode)
                    return null;

                var result = await response.Content.ReadFromJsonAsync<LoginResult>();
                if (result == null || string.IsNullOrEmpty(result.AccessToken))
                    return null;

                // Save new token
                await _sessionStorage.SetItemAsync("authToken", result.AccessToken);

                return result.AccessToken;
            }
            catch
            {
                return null;
            }
        }

        public async Task NotifyUserAuthentication(string token)
        {
            await _sessionStorage.SetItemAsync("authToken", token);

            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);
            var identity = new ClaimsIdentity(jwtToken.Claims, "jwtAuth");
            var user = new ClaimsPrincipal(identity);

            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(user)));
        }

        public async Task NotifyUserLogout()
        {
            try
            {
                await _httpClient.PostAsync("api/auth/logout", null);
            }
            catch
            {
                // ignore errors 
            }

            await _sessionStorage.RemoveItemAsync("authToken");

            var authState = Task.FromResult(new AuthenticationState(
                new ClaimsPrincipal(new ClaimsIdentity())));
            NotifyAuthenticationStateChanged(authState);
        }


        private class LoginResult
        {
            public string AccessToken { get; set; } = string.Empty;
        }
    }
}

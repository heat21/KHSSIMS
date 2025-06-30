using Blazored.LocalStorage;
using DAV.Client.Models.Auth;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Json;

namespace DAV.Client.Helpers
{
	public class CustomAuthStateProvider : AuthenticationStateProvider
	{
		private readonly ILocalStorageService _localStorage;
		private readonly HttpClient _http;
		private readonly NavigationManager _navigationManager;
		public CustomAuthStateProvider(ILocalStorageService localStorage, HttpClient http, NavigationManager navigationManager)
		{
			_localStorage = localStorage;
			_http = http;
			_navigationManager = navigationManager;
		}

		public override async Task<AuthenticationState> GetAuthenticationStateAsync()
		{
			string? token = await _localStorage.GetItemAsStringAsync("token");

			var identity = new ClaimsIdentity();
			_http.DefaultRequestHeaders.Authorization = null;

			if (!string.IsNullOrEmpty(token))
			{
				identity = new ClaimsIdentity(ParseClaimsFromJwt(token), "jwt");

				var expClaim = identity.FindFirst("exp");
				if (expClaim != null && long.TryParse(expClaim.Value, out var expTimestamp))
				{
					var expiration = DateTimeOffset.FromUnixTimeSeconds(expTimestamp).UtcDateTime;
					if (expiration <= DateTime.UtcNow)
					{
						await _localStorage.RemoveItemAsync("token");
						await _localStorage.RemoveItemAsync("refresh-token");
						_navigationManager.NavigateTo("/login");
					}
					else
					{
						_http.DefaultRequestHeaders.Authorization =
							new AuthenticationHeaderValue("Bearer", token.Replace("\"", ""));
					}
				}
				else
				{
					await _localStorage.RemoveItemAsync("token");
					await _localStorage.RemoveItemAsync("refresh-token");
					_navigationManager.NavigateTo("/login");
				}

				//_http.DefaultRequestHeaders.Authorization =
				//	new AuthenticationHeaderValue("Bearer", token.Replace("\"", ""));
			}

			var user = new ClaimsPrincipal(identity);
			var state = new AuthenticationState(user);

			NotifyAuthenticationStateChanged(Task.FromResult(state));

			return state;
		}

		public static IEnumerable<Claim> ParseClaimsFromJwt(string jwt)
		{
			var payload = jwt.Split('.')[1];
			var jsonBytes = ParseBase64WithoutPadding(payload);
			var keyValuePairs = JsonSerializer.Deserialize<Dictionary<string, object>>(jsonBytes);

			var claims = keyValuePairs!.Select(kvp => new Claim(kvp.Key, kvp.Value.ToString())).ToList();

			// username claim
			if (keyValuePairs!.TryGetValue("unique_name", out var username))
			{
				claims.Add(new Claim(ClaimTypes.Name, username.ToString()!));
			}

			// Handle roles if they are in an array
			if (keyValuePairs!.TryGetValue("role", out var roles))
			{
				if (roles is JsonElement rolesElement && rolesElement.ValueKind == JsonValueKind.Array)
				{
					claims.AddRange(rolesElement.EnumerateArray().Select(role => new Claim(ClaimTypes.Role, role.GetString())));
				}
				else if (roles is JsonElement roleElement && (roleElement.ValueKind == JsonValueKind.String || roleElement.ValueKind == JsonValueKind.Object))
				{
					claims.Add(new Claim(ClaimTypes.Role, roleElement.ToString()));
				}
			}

			return claims;
		}
		private static byte[] ParseBase64WithoutPadding(string base64)
		{
			switch (base64.Length % 4)
			{
				case 2: base64 += "=="; break;
				case 3: base64 += "="; break;
			}
			return Convert.FromBase64String(base64);
		}
	
		//public async Task< string?> GetTokenAsync()
		//{
		//	return await _localStorage.GetItemAsStringAsync("token");
		//}
		//public async Task< string?> GetRefreshTokenAsync()
		//{
		//	return await _localStorage.GetItemAsStringAsync("refrsh-token");
		//}
		//public async Task SetTokenAsync(string token)
		//{
		//	 await _localStorage.SetItemAsync("token", token); ;
		//}
	}
}

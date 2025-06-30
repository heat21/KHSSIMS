using Blazored.LocalStorage;
using DAV.Client.Models.Auth;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using System.Net.Http.Json;

namespace DAV.Client.Helpers;

public class TokenRefreshService : IAsyncDisposable
{
	private readonly IJSRuntime _jsRuntime;
	private readonly HttpClient _httpClient;
	private readonly AuthenticationStateProvider _authStateProvider;
	private PeriodicTimer? _timer;
	private readonly ILocalStorageService _localStorage;
	private IConfiguration _configuration;
	private CancellationTokenSource? _cts;

	public TokenRefreshService(IJSRuntime jsRuntime, HttpClient httpClient
		, AuthenticationStateProvider authStateProvider
		, ILocalStorageService localStorage
		, IConfiguration configuration)
	{
		_jsRuntime = jsRuntime;
		_httpClient = httpClient;
		_authStateProvider = authStateProvider;
		_localStorage = localStorage;
		_configuration = configuration;
	}

	//public async Task StartAsync()
	//{
	//	_timer = new PeriodicTimer(TimeSpan.FromMinutes(5)); // Adjust the interval as needed

	//	while (await _timer.WaitForNextTickAsync())
	//	{
	//		// Check user activity
	//		var isUserActive = await _jsRuntime.InvokeAsync<bool>("isUserActive");
	//		if (isUserActive)
	//		{
	//			await RefreshTokenAsync();
	//		}
	//	}
	//}

	public void Start()
	{
		_cts = new CancellationTokenSource();
		_ = Task.Run(() => RunAsync(_cts.Token));
	}

	private async Task RunAsync(CancellationToken cancellationToken)
	{
		using var timer = new PeriodicTimer(TimeSpan.FromMinutes(5));

		while (await timer.WaitForNextTickAsync(cancellationToken))
		{
			// Check user activity
			var isUserActive = await _jsRuntime.InvokeAsync<bool>("isUserActive");
			if (isUserActive)
			{
				await RefreshTokenAsync();
			}
		}
	}

	private async Task RefreshTokenAsync()
	{
		var refreshToken = await _localStorage.GetItemAsStringAsync("refresh-token");
		var token = await _localStorage.GetItemAsStringAsync("token");
		var userName = await _localStorage.GetItemAsStringAsync("user-name");
		if (token != null && refreshToken != null && userName != null)
		{
			var model = new RefreshToken
			{
				UserName = userName,
				TokenId = token,
				RefreshTokenId = refreshToken
			};
			var url = $"{_configuration["BaseApiUrl"]}login/refresh";
			var response = await _httpClient.PostAsJsonAsync(url, model);
			if (response.IsSuccessStatusCode)
			{
				var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponse>();

				await _localStorage.SetItemAsStringAsync("token", loginResponse!.Token!);
				await _localStorage.SetItemAsStringAsync("refresh-token", loginResponse!.RefreshToken!);
				await _authStateProvider.GetAuthenticationStateAsync();
			}
		}
	}

	//public ValueTask DisposeAsync()
	//{
	//	_timer?.Dispose();
	//	return ValueTask.CompletedTask;
	//}
	public async ValueTask DisposeAsync()
	{
		if (_cts != null)
		{
			_cts.Cancel();
			_cts.Dispose();
		}
	}
}


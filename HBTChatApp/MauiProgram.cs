using Microsoft.Extensions.Logging;
using HBTChatApp.Services;
using Microsoft.Extensions.Configuration;

namespace HBTChatApp;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
			});

		builder.Services.AddMauiBlazorWebView();

		#region API Configuration

		using var configStream = FileSystem
			.OpenAppPackageFileAsync("appsettings.json")
			.GetAwaiter()
			.GetResult();

		builder.Configuration.AddJsonStream(configStream);

		var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"];

		if (string.IsNullOrWhiteSpace(apiBaseUrl))
			throw new InvalidOperationException("API BaseUrl is missing from appsettings.json.");

		builder.Services.AddSingleton(new HttpClient
		{
			BaseAddress = new Uri(apiBaseUrl)
		});

		#endregion

		// Services
		builder.Services.AddSingleton<EmployeeRegistrationService>();
		builder.Services.AddSingleton<ChatService>();
		builder.Services.AddSingleton<ChatHubService>();

#if DEBUG
		builder.Services.AddBlazorWebViewDeveloperTools();
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}

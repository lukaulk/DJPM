using Microsoft.Extensions.Logging;
using DJPM.Core.Repositories;
using DJPM.Core.Services;
using DJPM.Core.Services.Abstractions;
using DJPM.App.ViewModels;
using DJPM.App.Pages;

namespace DJPM.App;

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
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		// DI registrations
		builder.Services.AddSingleton<IFileService, FileService>();
		builder.Services.AddSingleton<IMetadataService, MetadataService>();
		builder.Services.AddSingleton<IDriveService, DriveService>();
		builder.Services.AddSingleton<IAudioPreviewService, AudioPreviewService>();
		builder.Services.AddSingleton<ISetListRepository, JsonSetListRepository>();
		builder.Services.AddSingleton<IExportService, ExportService>();

		// ViewModels
		builder.Services.AddTransient<DashboardViewModel>();
		builder.Services.AddTransient<EditorViewModel>();
		builder.Services.AddTransient<ImportViewModel>();
		builder.Services.AddTransient<SettingsViewModel>();

		// Pages
		builder.Services.AddTransient<DashboardPage>();
		builder.Services.AddTransient<EditorPage>();
		builder.Services.AddTransient<ImportPage>();
		builder.Services.AddTransient<SettingsPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}

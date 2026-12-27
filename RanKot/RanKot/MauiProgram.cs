using Microsoft.Extensions.Logging;
using RanKot.Services;
using RanKot.ViewModels;

namespace RanKot;

public static class MauiProgram
{
	// יוצרת ומאתחלת את אובייקט האפליקציה של MAUI
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			// רישום הגופנים בשימוש האפליקציה
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

#if DEBUG
		builder.Logging.AddDebug();
#endif

		// רישום השירותים למכולת התלויות (Dependency Injection):
		// שירות המסד הוא singleton יחיד, וה-ViewModels נוצרים מחדש בכל בקשה
		builder.Services.AddSingleton<IDatabaseService, SQLiteDatabaseService>();
		// שירות נתוני השוק - שרת פייתון מקומי עם מטמון של 15 דקות
		builder.Services.AddSingleton<IStockService, StockService>();
		builder.Services.AddTransient<LoginViewModel>();
		builder.Services.AddTransient<RegisterViewModel>();
		builder.Services.AddTransient<StocksViewModel>();
		// ViewModel של מסך ניהול המשתמשים (מנהל בלבד) - מקבל את שירות המסד בהזרקה
		builder.Services.AddTransient<UsersViewModel>();

		return builder.Build();
	}
}
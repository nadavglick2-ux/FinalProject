using RanKot.Services;
using RanKot.Views;

namespace RanKot;

// נקודת הכניסה של האפליקציה - יוצרת את החלון הראשי ומאתחלת את MAUI
public partial class App : Application
{
	public App()
	{
		InitializeComponent();
		// טעינת השפה השמורה (עברית או אנגלית) לפני הצגת המסך הראשון
		LocalizationService.Load();
	}

	// יוצרת את החלון הראשי: מסך ההתחברות בתוך NavigationPage
	// (ה-NavigationPage מנהל את מחסנית המסכים ומאפשר ניווט בין מסכים)
	protected override Window CreateWindow(IActivationState? activationState)
	{
		// כיווניות ההתחלה נקבעת לפי השפה השמורה
		var flow = LocalizationService.IsRightToLeft
			? FlowDirection.RightToLeft
			: FlowDirection.LeftToRight;

		return new Window(new NavigationPage(new LoginPage())) { FlowDirection = flow };
	}
}
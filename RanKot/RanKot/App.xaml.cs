using RanKot.Views;

namespace RanKot;

// נקודת הכניסה של האפליקציה - יוצרת את החלון הראשי ומאתחלת את MAUI
public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	// יוצרת את החלון הראשי: מסך ההתחברות בתוך NavigationPage
	// (ה-NavigationPage מנהל את מחסנית המסכים ומאפשר ניווט בין מסכים)
	// הכיווניות נקבעת מראש לימין-לשמאל - האפליקציה מוצגת בעברית
	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new NavigationPage(new LoginPage())) { FlowDirection = FlowDirection.RightToLeft };
	}
}
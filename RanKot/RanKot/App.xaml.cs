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
	// הכיווניות נקבעת מראש לימין-לשמאל על החלון ועל דף הניווט -
	// כך כל המסכים יירשו את הכיווניות וטקסט עברי יתחיל מימין
	protected override Window CreateWindow(IActivationState? activationState)
	{
		var navigationPage = new NavigationPage(new LoginPage());
		navigationPage.FlowDirection = FlowDirection.RightToLeft;
		return new Window(navigationPage) { FlowDirection = FlowDirection.RightToLeft };
	}
}
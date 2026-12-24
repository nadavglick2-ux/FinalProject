namespace RanKot.Services;

// השפות הנתמכות באפליקציה: עברית (מימין לשמאל) ואנגלית (משמאל לימין)
public enum AppLanguage
{
    Hebrew = 0,
    English = 1
}

// שירות ההגדרות של השפה והכיווניות.
// שומר את הבחירה של המשתמש בהעדפות האפליקציה, ומחיל את כיוון הטקסט
// (עברית = ימין לשמאל, אנגלית = שמאל לימין) על כל חלון שפתוח.
public static class LocalizationService
{
    // המפתח שבו נשמרת השפה הנבחרת בהעדפות
    private const string LanguageKey = "app_language";

    // השפה הנוכחית; ברירת המחדל היא עברית
    public static AppLanguage Current { get; private set; } = AppLanguage.Hebrew;

    // האם הממשק מוצג מימין לשמאל
    public static bool IsRightToLeft => Current == AppLanguage.Hebrew;

    // שם השפה להצגה ברשימת הבחירה
    public static string DisplayName => Current == AppLanguage.Hebrew ? "עברית" : "English";

    // טעינת השפה השמורה מההעדפות (נקרא פעם אחת בעליית האפליקציה)
    public static void Load()
    {
        int saved = Preferences.Default.Get(LanguageKey, (int)AppLanguage.Hebrew);
        Current = saved == (int)AppLanguage.English ? AppLanguage.English : AppLanguage.Hebrew;
    }

    // קביעת שפה חדשה: שומרת, מחילה כיווניות ומעדכנת את הממשק
    public static void SetLanguage(AppLanguage language)
    {
        Current = language;
        Preferences.Default.Set(LanguageKey, (int)language);
        Apply();
    }

    // החלפה בין עברית לאנגלית - משמשת את כפתור השפה בתפריט
    public static AppLanguage Toggle()
    {
        SetLanguage(IsRightToLeft ? AppLanguage.English : AppLanguage.Hebrew);
        return Current;
    }

    // מחיל את הכיווניות על כל חלון פתוח של האפליקציה
    public static void Apply()
    {
        var flow = IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;

        if (Application.Current is null) return;

        foreach (var window in Application.Current.Windows)
        {
            window.FlowDirection = flow;

            // תמיכה גם בעמוד הראשי שבתוך חלון הניווט
            if (window.Page is NavigationPage navigationPage)
                navigationPage.FlowDirection = flow;
        }
    }
}

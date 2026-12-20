using Microsoft.Maui.Controls;

namespace RanKot.Services;

// שירות סטטי לניהול היסטוריית ניווט של "חזרה" ו"הבא", בדומה לדפדפן אינטרנט.
// השירות מחזיק מחסנית "הבא" (ForwardStack) - דפים שחזרנו מהם,
// אליהם אפשר לחזור עם לחצן ה"הבא".
public static class AppNavigation
{
    // מחסנית הדפים שמחכים לניווט "הבא" (עיקרון LIFO - האחרון שנכנס הוא הראשון שיוצא)
    private static readonly List<Page> ForwardStack = new();

    // מחזיר true אם יש יותר מעמוד אחד במחסנית הניווט -
    // כלומר אנחנו לא בעמוד הראשון (השורש) ולחצן "חזרה" רלוונטי
    public static bool CanGoBack(INavigation navigation) => navigation.NavigationStack.Count > 1;

    // מחזיר true אם יש לפחות דף אחד שמור במחסנית ה"הבא"
    public static bool CanGoForward => ForwardStack.Count > 0;

    // ניווט לעמוד חדש: דוחפים את העמוד למחסנית הניווט
    // ומנקים את מחסנית ה"הבא" - בדיוק כמו בדפדפן, ניווט לעמוד חדש
    // מבטל את האפשרות לחזור קדימה לעמודים שנצפו קודם
    public static async Task PushAsync(INavigation navigation, Page page)
    {
        ForwardStack.Clear();
        await navigation.PushAsync(page);
    }

    // ניווט אחורה: שומרים את העמוד הנוכחי במחסנית ה"הבא" ורק אז
    // מסירים אותו מהמחסנית - חובה לשמור לפני ההסרה, כדי שכאשר
    // המסך הקודם מופיע מחדש לחצן "הבא" יהיה כבר פעיל
    public static async Task GoBackAsync(INavigation navigation)
    {
        if (!CanGoBack(navigation))
            return;

        var currentPage = navigation.NavigationStack[navigation.NavigationStack.Count - 1];
        ForwardStack.Add(currentPage);
        await navigation.PopAsync();
    }

    // ניווט קדימה: לוקחים את הדף האחרון שנשמר במחסנית ה"הבא"
    // ודוחפים אותו חזרה למחסנית הניווט
    public static async Task GoForwardAsync(INavigation navigation)
    {
        if (ForwardStack.Count == 0)
            return;

        var page = ForwardStack[ForwardStack.Count - 1];
        ForwardStack.RemoveAt(ForwardStack.Count - 1);
        await navigation.PushAsync(page);
    }

    // איפוס מלא של היסטוריית הניווט - בשימוש בעת התנתקות,
    // כדי לא לאפשר ניווט "הבא" לעמודים מההתחברות הקודמת
    public static void ClearHistory() => ForwardStack.Clear();
}
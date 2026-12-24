using System.Windows.Input;
using RanKot.Services;

namespace RanKot.ViewModels;

// ה-ViewModel של המסך הראשי (התפריט) - נקודת המעבר לכל שאר המסכים
public class MenuViewModel : BaseViewModel
{
    // פקודות התפריט: רשימת מניות, אודות, החלפת שפה והתנתקות
    public ICommand StocksCommand { get; }
    public ICommand AboutCommand { get; }
    public ICommand ToggleLanguageCommand { get; }
    public ICommand LogoutCommand { get; }

    // אירועי ניווט - העמוד המחבר אותם מבצע את המעבר בפועל
    public event Action? GoToStocks;
    public event Action? GoToAbout;
    public event Action? Logout;
    // אירוע החלפת שפה - העמוד מציג הודעה ומרענן את הכיווניות
    public event Action<AppLanguage>? LanguageChanged;

    public MenuViewModel()
    {
        StocksCommand = new Command(() => GoToStocks?.Invoke());
        AboutCommand = new Command(() => GoToAbout?.Invoke());

        // החלפת שפה בין עברית לאנגלית - הכיווניות מתעדכנת מיד
        ToggleLanguageCommand = new Command(() =>
        {
            var language = LocalizationService.Toggle();
            OnPropertyChanged(nameof(LanguageButtonText));
            OnPropertyChanged(nameof(LanguageStatusText));
            LanguageChanged?.Invoke(language);
        });

        // ההתנתקות מנקה את המשתמש המחובר ומחזירה למסך ההתחברות
        LogoutCommand = new Command(() => { AppSession.CurrentUser = null; Logout?.Invoke(); });
    }

    // הטקסט שעל כפתור השפה: מציג את השפה שאליה אפשר לעבור
    public string LanguageButtonText =>
        LocalizationService.IsRightToLeft ? "English" : "עברית";

    // שורת הסבר קצרה על השפה הפעילה והכיווניות שלה
    public string LanguageStatusText =>
        LocalizationService.IsRightToLeft
            ? "שפה: עברית · כיווניות מימין לשמאל"
            : "שפה: English · כיווניות משמאל לימין";

    // מרענן את טקסטי השפה בתפריט (נקרא אחרי החלפה או בטעינה)
    public void RefreshLanguageTexts()
    {
        OnPropertyChanged(nameof(LanguageButtonText));
        OnPropertyChanged(nameof(LanguageStatusText));
    }
}

namespace RanKot.ViewModels;

// ה-ViewModel של מסך "אודות" - מציג את שם האפליקציה ותיאורה
public class AboutViewModel : BaseViewModel
{
    // שם האפליקציה
    public string AppName => "RanKot";
    // תיאור האפליקציה למשתמש
    public string Description => "אפליקציה לדירוג מניות והצגת גרפים, המיועדת למשקיעים פרטיים.";
}
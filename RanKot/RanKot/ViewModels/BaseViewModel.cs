using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace RanKot.ViewModels;

// מחלקת בסיס לכל ה-ViewModels - תומכת ב-PropertyChanged
// כדי שממשק המשתמש יתעדכן אוטומטית כאשר ערכים משתנים (מדגם ה-MVVM)
public class BaseViewModel : INotifyPropertyChanged
{
    // אירוע שמופעל כשמאפיין משתנה - ממשק המשתמש מאזין לו
    public event PropertyChangedEventHandler? PropertyChanged;

    // הפעלת אירוע PropertyChanged עבור שם המאפיין ששונה
    protected void OnPropertyChanged([CallerMemberName] string name = "")
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    // עדכון שדה בערך חדש - מפעיל את האירוע רק אם הערך באמת השתנה;
    // מחזיר true אם בוצע עדכון, ו-false אם הערך זהה כבר
    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string name = "")
    {
        if (Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(name);
        return true;
    }
}

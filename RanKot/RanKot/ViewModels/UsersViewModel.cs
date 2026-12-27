using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Input;
using RanKot.Models;
using RanKot.Services;

namespace RanKot.ViewModels;

// ה-ViewModel של מסך ניהול המשתמשים - מנהל בלבד:
// מציג את כל המשתמשים במערכת ברשימה נגללת (CollectionView),
// ומאפשר על המשתמש הנבחר: מחיקה, חסימה/פתיחה והעברת תפקיד.
// הגנות בטיחות: מנהל אינו יכול למחוק, לחסום או לשנות את התפקיד של עצמו.
public class UsersViewModel : BaseViewModel
{
    // שירות מסד הנתונים - משמש לשליפת המשתמשים ולפעולות הניהול
    private readonly IDatabaseService databaseService;

    // אוסף השורות המוצג ברשימה - מתעדכן אוטומטית בממשק
    public ObservableCollection<UserRow> Users { get; } = new();

    // המשתמש שנבחר מהרשימה - עליו פועלות פעולות הניהול
    private UserRow? selectedUser;
    public UserRow? SelectedUser
    {
        get => selectedUser;
        set => SetProperty(ref selectedUser, value);
    }

    // הודעת מצב: תוצאת פעולה או שגיאה
    private string statusMessage = "";
    public string StatusMessage
    {
        get => statusMessage;
        set => SetProperty(ref statusMessage, value);
    }

    // האם מתבצעת פעולה ברקע - משמש למחוון הטעינה
    private bool isBusy;
    public bool IsBusy
    {
        get => isBusy;
        set => SetProperty(ref isBusy, value);
    }

    // פקודת רענון ידני של הרשימה מהמסד
    public ICommand RefreshCommand { get; }
    // פקודות הפעולות על המשתמש הנבחר: מחיקה, חסימה/פתיחה והעברת תפקיד
    public ICommand DeleteCommand { get; }
    public ICommand ToggleBlockCommand { get; }
    public ICommand ToggleRoleCommand { get; }

    public UsersViewModel(IDatabaseService databaseService)
    {
        this.databaseService = databaseService;

        RefreshCommand = new Command(async () => await LoadUsersAsync());
        DeleteCommand = new Command(async () => await DeleteSelectedAsync());
        ToggleBlockCommand = new Command(async () => await ToggleBlockAsync());
        ToggleRoleCommand = new Command(async () => await ToggleRoleAsync());

        _ = LoadUsersAsync();
    }

    // טוענת את כל המשתמשים מהמסד וממלאות את הרשימה;
    // בשגיאה רושמת את הפרטים לפלט הדיבוג ולא שוברות את האפליקציה
    private async Task LoadUsersAsync()
    {
        IsBusy = true;
        try
        {
            var users = await databaseService.GetAllUsersAsync();
            Users.Clear();
            foreach (var user in users)
                Users.Add(new UserRow(user));
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Failed to load users: {ex.Message}");
            StatusMessage = "שגיאה בטעינת המשתמשים.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    // מחיקת המשתמש הנבחר יחד עם התגובות ורשימות המעקב שכתב
    private async Task DeleteSelectedAsync()
    {
        var row = SelectedUser;
        if (row == null)
        {
            StatusMessage = "יש לבחור משתמש מהרשימה.";
            return;
        }
        if (row.Id == AppSession.CurrentUser?.Id)
        {
            StatusMessage = "לא ניתן למחוק את החשבון שלך.";
            return;
        }

        IsBusy = true;
        try
        {
            int deleted = await databaseService.DeleteUserAsync(row.Id);
            StatusMessage = deleted > 0
                ? $"המשתמש {row.Username} נמחק."
                : "לא נמצא משתמש למחיקה.";
            SelectedUser = null;
            await LoadUsersAsync();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Delete user failed: {ex.Message}");
            StatusMessage = "שגיאה במחיקת המשתמש.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    // החלפת סטטוס החשבון: חסימה מונעת כניסה למערכת, פתיחה מחזירה גישה
    private async Task ToggleBlockAsync()
    {
        var row = SelectedUser;
        if (row == null)
        {
            StatusMessage = "יש לבחור משתמש מהרשימה.";
            return;
        }
        if (row.Id == AppSession.CurrentUser?.Id)
        {
            StatusMessage = "לא ניתן לחסום את עצמך.";
            return;
        }

        IsBusy = true;
        try
        {
            row.User.IsBlocked = !row.User.IsBlocked;
            await databaseService.SaveUserAsync(row.User);
            StatusMessage = row.User.IsBlocked
                ? $"המשתמש {row.Username} נחסם."
                : $"המשתמש {row.Username} נפתח.";
            await LoadUsersAsync();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Toggle block failed: {ex.Message}");
            StatusMessage = "שגיאה בעדכון סטטוס המשתמש.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    // העברת תפקיד: מ"משתמש" ל"מנהל" ולהפך - מנהל יכול להעניק או להסיר הרשאת ניהול
    private async Task ToggleRoleAsync()
    {
        var row = SelectedUser;
        if (row == null)
        {
            StatusMessage = "יש לבחור משתמש מהרשימה.";
            return;
        }
        if (row.Id == AppSession.CurrentUser?.Id)
        {
            StatusMessage = "לא ניתן לשנות את התפקיד של עצמך.";
            return;
        }

        IsBusy = true;
        try
        {
            row.User.Role = row.User.Role == UserRoles.Administrator
                ? UserRoles.User
                : UserRoles.Administrator;
            await databaseService.SaveUserAsync(row.User);
            StatusMessage = $"תפקיד המשתמש {row.Username} עודכן.";
            await LoadUsersAsync();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Toggle role failed: {ex.Message}");
            StatusMessage = "שגיאה בעדכון התפקיד.";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
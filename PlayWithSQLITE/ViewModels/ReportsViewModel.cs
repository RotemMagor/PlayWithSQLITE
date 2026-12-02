using System.Collections.ObjectModel;
using System.Windows.Input;
using PlayWithSQLITE.Models.DTOs;
using PlayWithSQLITE.Services;

namespace PlayWithSQLITE.ViewModels;

/// <summary>
/// ViewModel למסך הדוחות והשאילתות המתקדמות (ReportsPage).
/// האוספים ו-StatusMessage מוכנים ומחוברים ל-XAML.
/// משימתכם בשלב 5 (ראו מדריך 05): יצירת הפקודות (ICommand) והפעלת שאילתות הדוחות מ-IDatabaseService!
/// </summary>
public class ReportsViewModel : BaseViewModel
{
    private readonly IDatabaseService _databaseService;
    private string _statusMessage = string.Empty;

    public ObservableCollection<CourseGradeSummary> CourseSummaries { get; } = new();
    public ObservableCollection<GradeLevelCount> GradeDistributions { get; } = new();

    public string StatusMessage
    {
        get => _statusMessage;
        set
        {
            if (_statusMessage == value) return;
            _statusMessage = value;
            OnPropertyChanged();
        }
    }

    // 💡 שלב 5: שלוש הפקודות המקושרות לכפתורים ב-ReportsPage.xaml
    public ICommand? LoadReportsCommand { get; }
    public ICommand? SeedDataCommand { get; }
    public ICommand? ClearDataCommand { get; }

    public ReportsViewModel(IDatabaseService databaseService)
    {
        _databaseService = databaseService;
        Title = "דוחות ושאילתות מתקדמות (JOIN & GROUP BY)";
        LoadReportsCommand = new Command(async () => await LoadReportsAsync());
        SeedDataCommand = new Command(async () => await SeedDataAsync());
        ClearDataCommand = new Command(async () => await ClearDataAsync());
        // 💡 TODO (Student - שלב 5, ראו מדריך 05):
        // אתחלו כאן את שלוש הפקודות:
        // 1. LoadReportsCommand — טוענת את דוחות ה-JOIN וה-GROUP BY (LoadReportsAsync).
        // 2. SeedDataCommand — זורעת נתוני הדגמה למסד ומרעננת את הדוחות (SeedDataAsync).
        // 3. ClearDataCommand — מרוקנת את המסד ואת האוספים (ClearDataAsync).
    }

    public async Task LoadReportsAsync()
    {
        if (IsLoading) return;
        try
        {
            IsLoading = true;
            StatusMessage = "טוען דוחות...";

            var summaries = await _databaseService.GetCourseGradeSummariesAsync();
            CourseSummaries.Clear();
            foreach (var summary in summaries)
            {
                CourseSummaries.Add(summary);
            }

            var distributions = await _databaseService.GetStudentDistributionByGradeLevelAsync();
            GradeDistributions.Clear();
            foreach (var dist in distributions)
            {
                GradeDistributions.Add(dist);
            }

            StatusMessage = $"נטענו {CourseSummaries.Count} דוחות קורסים ו-{GradeDistributions.Count} שכבות גיל.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"שגיאה בטעינת דוחות: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task SeedDataAsync()
    {
        if (IsLoading) return;
        try
        {
            IsLoading = true;
            StatusMessage = "יוצר נתוני הדגמה...";
            await _databaseService.SeedSampleDataAsync();
        }
        catch (Exception ex)
        {
            StatusMessage = $"שגיאה ביצירת נתונים: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }

        await LoadReportsAsync();
    }

    private async Task ClearDataAsync()
    {
        if (IsLoading) return;
        try
        {
            IsLoading = true;
            StatusMessage = "מרוקן מסד נתונים...";
            await _databaseService.ClearAllDataAsync();

            CourseSummaries.Clear();
            GradeDistributions.Clear();
            StatusMessage = "מסד הנתונים רוקן בהצלחה.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"שגיאה בריקון המסד: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }
}

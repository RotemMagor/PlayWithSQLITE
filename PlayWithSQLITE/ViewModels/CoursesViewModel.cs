using System.Collections.ObjectModel;
using System.Windows.Input;
using PlayWithSQLITE.Models;
using PlayWithSQLITE.Services;

namespace PlayWithSQLITE.ViewModels;

/// <summary>
/// ViewModel לניהול מסך הקורסים (CoursesPage).
/// תשתית המאפיינים והאוספים מוכנה ומקושרת ל-XAML.
/// משימתכם בשלב 5 (ראו מדריך 05): יצירת הפקודות (ICommand) וחיבורן ל-IDatabaseService!
/// </summary>
public class CoursesViewModel : BaseViewModel
{
    private readonly IDatabaseService _databaseService;
    private string _newCourseTitle = string.Empty;
    private int _newCourseCredits = 3;
    private string _newCourseDescription = string.Empty;
    private Teacher? _selectedTeacher;
    private Course? _selectedCourse;

    public ObservableCollection<Course> Courses { get; } = new();
    public ObservableCollection<Teacher> Teachers { get; } = new();

    public string NewCourseTitle
    {
        get => _newCourseTitle;
        set
        {
            if (_newCourseTitle == value) return;
            _newCourseTitle = value;
            OnPropertyChanged();
            (AddCourseCommand as Command)?.ChangeCanExecute();
        }
    }

    public int NewCourseCredits
    {
        get => _newCourseCredits;
        set
        {
            if (_newCourseCredits == value) return;
            _newCourseCredits = value;
            OnPropertyChanged();
        }
    }

    public string NewCourseDescription
    {
        get => _newCourseDescription;
        set
        {
            if (_newCourseDescription == value) return;
            _newCourseDescription = value;
            OnPropertyChanged();
        }
    }

    public Teacher? SelectedTeacher
    {
        get => _selectedTeacher;
        set
        {
            if (_selectedTeacher == value) return;
            _selectedTeacher = value;
            OnPropertyChanged();
            (AddCourseCommand as Command)?.ChangeCanExecute();
        }
    }

    public Course? SelectedCourse
    {
        get => _selectedCourse;
        set
        {
            if (_selectedCourse == value) return;
            _selectedCourse = value;
            OnPropertyChanged();
        }
    }

    // 💡 שלב 5: מאפייני הפקודות המקושרים לכפתורים ב-CoursesPage.xaml
    public ICommand? LoadCoursesCommand { get; }
    public ICommand? AddCourseCommand { get; }
    public ICommand? DeleteCourseCommand { get; }

    public CoursesViewModel(IDatabaseService databaseService)
    {
        _databaseService = databaseService;
        Title = "ניהול קורסים ומורים מקושרים";

        // 💡 TODO (Student - שלב 5, ראו מדריך 05):
        // אתחלו כאן את שלוש הפקודות:
        // 1. LoadCoursesCommand — תפעיל אסינכרונית את LoadCoursesAsync().
        // 2. AddCourseCommand — תפעיל אסינכרונית את AddCourseAsync() עם תנאי CanExecute (CanAddCourse).
        // 3. DeleteCourseCommand — פקודה המקבלת Course ותפעיל את DeleteCourseAsync(course).
        LoadCoursesCommand = new Command(async () => await LoadCoursesAsync());
        AddCourseCommand = new Command(async () => await AddCourseAsync(), CanAddCourse);
        DeleteCourseCommand = new Command<Course>(async (course) => await DeleteCourseAsync(course));
    }

    private bool CanAddCourse()
    {
        return !string.IsNullOrWhiteSpace(NewCourseTitle) && SelectedTeacher != null;
    }

    public async Task LoadCoursesAsync()
    {
        if (IsLoading) return;
        try
        {
            IsLoading = true;

            var teachersList = await _databaseService.GetTeachersAsync();
            Teachers.Clear();
            foreach (var teacher in teachersList)
            {
                Teachers.Add(teacher);
            }

            var coursesList = await _databaseService.GetCoursesAsync(includeRelations: true);
            Courses.Clear();
            foreach (var course in coursesList)
            {
                Courses.Add(course);
            }
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task AddCourseAsync()
    {
        if (!CanAddCourse()) return;

        var course = new Course
        {
            Title = NewCourseTitle.Trim(),
            Description = NewCourseDescription.Trim(),
            Credits = NewCourseCredits,
            TeacherId = SelectedTeacher!.Id
        };

        await _databaseService.SaveCourseAsync(course);

        NewCourseTitle = string.Empty;
        NewCourseDescription = string.Empty;
        NewCourseCredits = 3;
        SelectedTeacher = null;

        await LoadCoursesAsync();
    }

    private async Task DeleteCourseAsync(Course? course)
    {
        if (course == null) return;

        await _databaseService.DeleteCourseAsync(course);
        await LoadCoursesAsync();
    }
}

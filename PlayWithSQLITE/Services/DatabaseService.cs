using PlayWithSQLITE.Models;
using PlayWithSQLITE.Models.DTOs;
using SQLite;
using SQLiteNetExtensionsAsync.Extensions;

namespace PlayWithSQLITE.Services;

/// <summary>
/// מחלקת שירות מסד הנתונים המממשת את החוזה IDatabaseService — זוהי נקודת הפתיחה שלכם ב-main!
/// 
/// 🚀 כיצד לעבוד?
/// 1. פתחו את קובץ ההדרכה הראשי: Learning/Guides/00-Master-Assignment.md
/// 2. שלב 1: התקינו את החבילות היציבות דרך Manage NuGet Packages, למדו את תרשים ה-ERD
///    וקשטו את 4 המחלקות בתיקיית Models (כולל קשרי גומלין ו-CascadeOperation).
/// 3. שלב 2: השלימו את מחלקת Constants, והגדירו כאן את החיבור האסינכרוני ואת פעולות ה-CRUD הבסיסיות.
/// 4. שלב 3: ממשו את פעולות קשרי הגומלין (1:N ו-M:N) באמצעות SQLiteNetExtensions.Async.
/// 5. שלב 4: ממשו את השאילתות המתקדמות (JOIN, GROUP BY, COUNT, SUM, AVG, SKIP/TAKE).
/// 6. שלב 5: רשמו את השירות ב-DI Container (MauiProgram.cs) וצרו את הפקודות ב-ViewModels!
/// 
/// 💡 ענפי הפתרון לבדיקה עצמית ב-Git:
/// - git checkout step-01-packages-and-models
/// - git checkout step-02-constants-and-basic-crud
/// - git checkout step-03-relationships
/// - git checkout step-04-queries-aggregations-join
/// - git checkout step-05-di-and-viewmodels
/// - git checkout step-06-full-solution
/// </summary>
public class DatabaseService : IDatabaseService
{
    // 💡 שלב 2: לאחר התקנת החבילות, אילו using directives יש להוסיף בראש הקובץ?
    // הגדירו כאן שדה פרטי עבור אובייקט החיבור האסינכרוני של sqlite-net-pcl (למשל _database).

   private SQLiteAsyncConnection? _database;
    private readonly string _dbPath;

    public DatabaseService()
    {
        // 💡 שלב 2: לאחר שתשלימו את מחלקת Constants, החליפו את השורה הזו כך שתשתמש ב-Constants.DatabasePath!
        _dbPath = Constants.DatabasePath;
    }

    // בנאי נוסף להזרקת נתיב מותאם — משמש את בדיקות היחידה (xUnit v3) לעבודה מול קובץ זמני מבודד
    public DatabaseService(string dbPath)
    {
        _dbPath = dbPath;
    }

    // ==========================================
    // שלב 2: אתחול פנימי אוטומטי (InitDBAsync — ראו מדריך 02)
    // ==========================================

    private async Task InitDBAsync()
    {
        if (_database != null) return;
        _database= new SQLiteAsyncConnection(_dbPath, Constants.Flags);
        await _database.CreateTableAsync<Teacher>();
        await _database.CreateTableAsync<Course>();
        await _database.CreateTableAsync<Student>();
        await _database.CreateTableAsync<Enrollment>();
       
    }

    public async Task ClearAllDataAsync()
    {
        await InitDBAsync();
        await _database!.DeleteAllAsync<Enrollment>();
        await _database.DeleteAllAsync<Course>();
        await _database.DeleteAllAsync<Student>();
        await _database.DeleteAllAsync<Teacher>();
        // 💡 ניקוי נתונים (שלב 2):
        // באיזו מתודה מוחקים את כל הרשומות מטבלה? ומדוע חשוב למחוק תחילה את Enrollments ורק בסוף את Teachers?
    }

    public async Task SeedSampleDataAsync()
    {
        await InitDBAsync();
        var teachersCount = await _database!.Table<Teacher>().CountAsync();
        if(teachersCount > 0) return;
        var teacher1 = new Teacher { FullName="ישראל ישראלי", Email = "israel@school.org", Department = "מדעי המחשב" };
        var teacher2= new Teacher { FullName="שרה לוי", Email="sara@school.org", Department = "מתמטיקה" };
        var teacher3 = new Teacher { FullName = "דוד כהן", Email = "david@school.org",Department = "פיזיקה" };
        await _database.InsertAsync(teacher1);
        await _database.InsertAsync(teacher2);
        await _database.InsertAsync(teacher3);

        var course1 = new Course {Title = "תכנות ב' - C# MAUI", Credits = 5, Description = "פיתוח אפליקציות מובייל חוצות-פלטפורמות",TeacherId = teacher1.Id};
        var course2 = new Course {Title = "מבני נתונים ואלגוריתמים", Credits = 4, Description = "יסודות התכנות ומבני נתונים",TeacherId = teacher1.Id};
        var course3 = new Course {Title = "חדו'א לתלמידי מדעי המחשב", Credits = 4, Description ="חשבון אינפיניטסימלי", TeacherId = teacher2.Id};
        var course4 = new Course {Title = "מכניקה קלאסית וחשמל", Credits = 3, Description = "מעבדות ופיזיקה מעשית",TeacherId = teacher3.Id};

        await _database.InsertAsync(course1);
        await _database.InsertAsync(course2);
        await _database.InsertAsync(course3);
        await _database.InsertAsync(course4);

        var students = new List<Student>{
    new() { FirstName = "נועם", LastName = "אברהם", Email = "noam@students.org",
        GradeLevel = 11, BirthDate = new DateTime(2009, 3, 15) },

    new() { FirstName = "מאיה", LastName = "כהן", Email = "maya@students.org",
        GradeLevel = 11, BirthDate = new DateTime(2009, 7, 22) },

    new() { FirstName = "יונתן", LastName = "מזרחי", Email = "yonatan@students.org",
        GradeLevel = 12, BirthDate = new DateTime(2008, 1, 10) },

    new() { FirstName = "תמר", LastName = "גבאי", Email = "tamara@students.org",
        GradeLevel = 12, BirthDate = new DateTime(2008, 11, 5) },

    new() { FirstName = "אורי", LastName = "לוי", Email = "oria@students.org",
        GradeLevel = 10, BirthDate = new DateTime(2010, 5, 30) },

    new() { FirstName = "רוני", LastName = "פרץ", Email = "ronia@students.org",
        GradeLevel = 10, BirthDate = new DateTime(2010, 9, 18) }
};
        foreach (var s in students)
            await _database.InsertAsync(s);

    var enrollments = new List<Enrollment>
{
    new() { StudentId = students[0].Id, CourseId = course1.Id, Grade = 95, IsPaid = true },

    new() { StudentId = students[0].Id, CourseId = course2.Id, Grade = 88, IsPaid = true },

    new() { StudentId = students[1].Id, CourseId = course1.Id, Grade = 92, IsPaid = true },

    new() { StudentId = students[1].Id, CourseId = course3.Id, Grade = 85, IsPaid = true },

    new() { StudentId = students[2].Id, CourseId = course1.Id, Grade = 78, IsPaid = true },

    new() { StudentId = students[2].Id, CourseId = course4.Id, Grade = 91, IsPaid = false },

    new() { StudentId = students[3].Id, CourseId = course2.Id, Grade = 97, IsPaid = true },

    new() { StudentId = students[3].Id, CourseId = course3.Id, Grade = 94, IsPaid = true },

    new() { StudentId = students[4].Id, CourseId = course4.Id, Grade = 82, IsPaid = true },

    new() { StudentId = students[5].Id, CourseId = course1.Id, Grade = 89, IsPaid = true }
};

        foreach (var e in enrollments)
            await _database.InsertAsync(e);
    }

    // ==========================================
    // שלב 2: CRUD בסיסי - מורים (ראו מדריך 02)
    // ==========================================

    // Read All: מחזירה את כל המורים ממוינים א-ב לפי FullName
    public async Task<List<Teacher>> GetTeachersAsync()
    {
        await InitDBAsync();
        return await _database!.Table<Teacher>() .OrderBy(t => t.FullName).ToListAsync();
    }
    
    // Read By Id: מחזירה מורה לפי id מבוקש
    // אם לא קיים מורה, מחזירה null
    // includeCourses בשלב 3 מאפשרת שליפת קורסים (יתממש בהמשך)
    public async Task<Teacher?> GetTeacherByIdAsync(int id, bool includeCourses = false)
    {
        await InitDBAsync();
        return await _database!.Table<Teacher>().FirstOrDefaultAsync(t => t.Id == id);
    }

    // Create / Update (Upsert): מקבלת Teacher;
    // אם Id != 0 מעדכנת, אחרת מוסיפה רשומה חדשה
    public async Task<int> SaveTeacherAsync(Teacher teacher)
    { await InitDBAsync();
        if (teacher.Id != 0)
            return await _database!.UpdateAsync(teacher);

        return await _database!.InsertAsync(teacher);
    }

    public async Task<int> DeleteTeacherAsync(Teacher teacher)
    {
        await InitDBAsync();
        return await _database!.DeleteAsync(teacher);
    }

    // ==========================================
    // שלב 2 ושלב 3: CRUD וקשרים - קורסים (ראו מדריכים 02 ו-03)
    // ==========================================

    public async Task<List<Course>> GetCoursesAsync(bool includeRelations = false)
    {
        await InitDBAsync();
        return await _database!.GetAllWithChildrenAsync<Course>();
    }

    public async Task<Course?> GetCourseByIdAsync(int id, bool includeRelations = true)
    {
        await InitDBAsync();
        return await _database!.Table<Course>().FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<int> SaveCourseAsync(Course course)
    {
        await InitDBAsync();
        if(course.Id != 0)
            return await _database!.UpdateAsync(course);
        return await _database!.InsertAsync(course);
    }

    public async Task<int> DeleteCourseAsync(Course course)
    {
        await InitDBAsync();
        return await _database!.DeleteAsync(course);
    }

    // ==========================================
    // שלב 2 ושלב 4: CRUD ודפדוף - תלמידים (ראו מדריכים 02 ו-04)
    // ==========================================

    public async Task<List<Student>> GetStudentsAsync(int skip = 0, int take = 20)
    {
        await InitDBAsync();
        return await _database!.Table<Student>().OrderBy(s => s.FirstName).Skip(skip).Take(take).ToListAsync();
    }

    public async Task<int> GetStudentsCountAsync()
    {
        await InitDBAsync();
        return await _database!.Table<Student>().CountAsync();
    }

    public async Task<Student?> GetStudentByIdAsync(int id, bool includeCourses = false)
    {
        await InitDBAsync();
        return await _database!.Table<Student>().FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<int> SaveStudentAsync(Student student)
    {
        await InitDBAsync();
        if(student.Id != 0)
            return await _database!.UpdateAsync(student);
        return await _database!.InsertAsync(student);
    }

    public async Task<int> DeleteStudentAsync(Student student)
    {
        await InitDBAsync();
        return await _database!.DeleteAsync(student);
    }

    // ==========================================
    // שלב 3: קשרי גומלין ורישומים (Enrollments - ראו מדריך 03)
    // ==========================================

    public async Task<List<Enrollment>> GetEnrollmentsAsync()
    {
        await InitDBAsync();
        return await _database!.GetAllWithChildrenAsync<Enrollment>();
    }

    public async Task<int> EnrollStudentAsync(int studentId, int courseId, double? grade = null, bool isPaid = false)
    {
        await InitDBAsync();
        var enrollment = new Enrollment
        {
            StudentId = studentId,
            CourseId = courseId,
            Grade = grade,
            IsPaid = isPaid
        };
        return await _database!.InsertAsync(enrollment);
    }

    public async Task<int> UpdateEnrollmentGradeAsync(int enrollmentId, double grade)
    {
        await InitDBAsync();
        var enrollment = await _database!.FindAsync<Enrollment>(enrollmentId);
        if (enrollment == null) return 0;

        enrollment.Grade = grade;
        return await _database!.UpdateAsync(enrollment);
    }

    public async Task<int> RemoveEnrollmentAsync(int studentId, int courseId)
    {
        await InitDBAsync();
        return await _database!.Table<Enrollment>()
            .Where(e => e.StudentId == studentId && e.CourseId == courseId)
            .DeleteAsync();
    }

    // ==========================================
    // שלב 4: שאילתות מורכבות: JOIN, GROUP BY, SUM, COUNT, AVG (ראו מדריך 04)
    // ==========================================

    public async Task<List<CourseGradeSummary>> GetCourseGradeSummariesAsync()
    {
        await InitDBAsync();

        string sql = @"
    SELECT 
        c.Id AS CourseId,
        c.Title AS CourseTitle,
        IFNULL(t.FullName, 'אין מורה') AS TeacherName,
        COUNT(e.Id) AS StudentCount,
        IFNULL(AVG(e.Grade), 0) AS AverageGrade,
        IFNULL(MAX(e.Grade), 0) AS MaxGrade,
        IFNULL(MIN(e.Grade), 0) AS MinGrade
    FROM Courses c
    LEFT JOIN Teachers t ON c.TeacherId = t.Id
    LEFT JOIN Enrollments e ON c.Id = e.CourseId
    GROUP BY c.Id, c.Title, t.FullName
    ORDER BY c.Title";

        return await _database!.QueryAsync<CourseGradeSummary>(sql);
    }

    public async Task<List<StudentTranscriptItem>> GetStudentTranscriptAsync(int studentId)
    {
        await InitDBAsync();
        string sql = @"SELECT 
        e.Id AS EnrollmentId,
e.StudentId AS StudentId,
        c.Id AS CourseId,
        c.Title AS CourseTitle,
        c.Credits AS Credits,
        t.FullName AS TeacherName,
        e.Grade AS Grade,
        e.IsPaid AS IsPaid
    FROM Enrollments e
    INNER JOIN Courses c ON e.CourseId = c.Id
    INNER JOIN Students s ON e.StudentId = s.Id
    LEFT JOIN Teachers t ON c.TeacherId = t.Id
    WHERE e.StudentId = ?
    ORDER BY c.Title";

        // 💡 גיליון ציונים אישי (חיבור 4 טבלאות):
        // חברו בין Enrollments, Students, Courses ו-Teachers (שימו לב מתי INNER JOIN ומתי LEFT JOIN),
        // וסננו לפי studentId באמצעות פרמטר בטוח (?) נגד SQL Injection.
        return await _database!.QueryAsync<StudentTranscriptItem>(sql, studentId);
    }

    public async Task<List<GradeLevelCount>> GetStudentDistributionByGradeLevelAsync()
    {
        await InitDBAsync();
        string sql = @"
            SELECT 
                GradeLevel,
                COUNT(*) AS StudentCount
            FROM Students
            GROUP BY GradeLevel
            ORDER BY GradeLevel";
        // 💡 התפלגות שכבות (GROUP BY + COUNT):
        // קבצו את טבלת Students לפי GradeLevel וספרו כמה תלמידים יש בכל שכבה.
        return await _database!.QueryAsync<GradeLevelCount>(sql);
    }

    public async Task<int> GetTotalCreditsForStudentAsync(int studentId)
    {
        await InitDBAsync();
        string sql = @"
            SELECT 
                IFNULL(SUM(c.Credits), 0) AS TotalCredits
            FROM Enrollments e
            INNER JOIN Courses c ON e.CourseId = c.Id
            WHERE e.StudentId = ?
            GROUP BY e.StudentId";
        // 💡 חישוב סכום סקלרי (INNER JOIN + SUM + ExecuteScalarAsync):
        // חברו בין Enrollments ל-Courses, סננו לפי studentId, וחשבו את סכום ה-Credits (עם IFNULL למקרה של 0 קורסים).
        return await _database!.ExecuteScalarAsync<int>(sql, studentId);
    }

   
}

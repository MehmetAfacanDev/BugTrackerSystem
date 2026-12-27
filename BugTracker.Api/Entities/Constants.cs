namespace BugTracker.Api.Entities;

// Sabit metinler tek yerde: yazım hatası derleme aşamasında yakalanır
public static class Roles
{
    public const string Tester = "TESTER";
    public const string Developer = "DEVELOPER";
    public const string Admin = "ADMIN";

    public const string Staff = Developer + "," + Admin;
    public static readonly string[] All = [Tester, Developer, Admin];
}

public static class BugStatus
{
    public const string New = "New";                   // Yeni
    public const string InProgress = "InProgress";     // Geliştiricide
    public const string ReadyForTest = "ReadyForTest"; // Teste hazır
    public const string Reopened = "Reopened";         // Testten döndü
    public const string Rejected = "Rejected";         // Hata değil
    public const string Closed = "Closed";             // Doğrulandı, kapandı

    public static readonly string[] All = [New, InProgress, ReadyForTest, Reopened, Rejected, Closed];
}

public static class BugSeverity
{
    public static readonly string[] All = ["Low", "Medium", "High", "Critical"];
}

public static class CommentType
{
    public const string Comment = "Comment";
    public const string TestFeedback = "TestFeedback";
    public const string StatusChange = "StatusChange";
}

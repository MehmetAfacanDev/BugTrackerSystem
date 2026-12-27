using BugTracker.Api.Entities;
using static BugTracker.Api.Entities.BugStatus;

namespace BugTracker.Api.Services;

// Durum makinesi: hangi geçiş mümkün ve kim yapabilir? (Kuralların tamamı tek yerde)
public static class BugWorkflow
{
    private enum Actor { Developer, Reporter }

    private static readonly Dictionary<(string From, string To), Actor> Transitions = new()
    {
        [(New, InProgress)] = Actor.Developer,
        [(New, Rejected)] = Actor.Developer,
        [(InProgress, ReadyForTest)] = Actor.Developer,
        [(InProgress, Rejected)] = Actor.Developer,
        [(Reopened, InProgress)] = Actor.Developer,
        [(Reopened, Rejected)] = Actor.Developer,
        [(ReadyForTest, Closed)] = Actor.Reporter,
        [(ReadyForTest, Reopened)] = Actor.Reporter,
        [(Rejected, Closed)] = Actor.Reporter,
        [(Rejected, Reopened)] = Actor.Reporter,
    };

    public static bool IsValid(string from, string to) => Transitions.ContainsKey((from, to));

    // Admin her geçerli geçişi yapabilir; geliştirici başkasına atanmış hataya dokunamaz
    public static bool CanPerform(Bug bug, string to, CurrentUser user)
    {
        if (!Transitions.TryGetValue((bug.Status, to), out var actor)) return false;
        if (user.IsAdmin) return true;

        return actor == Actor.Developer
            ? user.IsDeveloper && (bug.AssigneeId == null || bug.AssigneeId == user.Id)
            : bug.ReporterId == user.Id;
    }

    public static IReadOnlyList<string> AllowedFor(Bug bug, CurrentUser user) =>
        All.Where(to => CanPerform(bug, to, user)).ToList();
}

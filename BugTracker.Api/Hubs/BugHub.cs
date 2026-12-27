using BugTracker.Api.Exceptions;
using BugTracker.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace BugTracker.Api.Hubs;

// Canlı bildirim merkezi (/hubs/bugs); odalar: bug-{id}, user-{id}, staff
[Authorize]
public class BugHub : Hub
{
    public const string StaffGroup = "staff";
    public static string BugGroup(int bugId) => $"bug-{bugId}";
    public static string UserGroup(int userId) => $"user-{userId}";

    private readonly IBugService _bugService;

    public BugHub(IBugService bugService) => _bugService = bugService;

    public override async Task OnConnectedAsync()
    {
        var user = CurrentUser.From(Context.User!);
        await Groups.AddToGroupAsync(Context.ConnectionId, UserGroup(user.Id));
        if (!user.IsTester)
            await Groups.AddToGroupAsync(Context.ConnectionId, StaffGroup);

        await base.OnConnectedAsync();
    }

    // Detay ekranı açılınca çağrılır
    public async Task JoinBug(int bugId)
    {
        try
        {
            await _bugService.GetByIdAsync(bugId, CurrentUser.From(Context.User!)); // Sahiplik denetimi
        }
        catch (NotFoundException)
        {
            throw new HubException("Bu hatanın odasına katılma yetkiniz yok.");
        }

        await Groups.AddToGroupAsync(Context.ConnectionId, BugGroup(bugId));
    }

    public Task LeaveBug(int bugId) => Groups.RemoveFromGroupAsync(Context.ConnectionId, BugGroup(bugId));
}

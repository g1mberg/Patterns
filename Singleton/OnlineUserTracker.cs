using System.Collections.Concurrent;

namespace Patterns.Singleton;

public class OnlineUserTracker
{
    private static readonly Lazy<OnlineUserTracker> _instance =
        new(() => new OnlineUserTracker());

    public static OnlineUserTracker Instance => _instance.Value;

    //ConcurrentDictionary - потокобезопасен если что
    private readonly ConcurrentDictionary<string, DateTime> _activeUsers = new();

    private OnlineUserTracker() { }

    public void UserConnected(string userId)
        => _activeUsers[userId] = DateTime.UtcNow;

    public void UserDisconnected(string userId)
        => _activeUsers.TryRemove(userId, out _);

    public bool IsOnline(string userId)
        => _activeUsers.ContainsKey(userId);

    public int GetOnlineCount()
        => _activeUsers.Count;

    public IEnumerable<string> GetAllOnline()
        => _activeUsers.Keys;
}
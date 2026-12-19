using Microsoft.Extensions.Caching.Memory;

namespace Application.Common;

public static class CacheKeys
{
    public const string RoomTypes = "roomtypes";

    public static string Room(int id) => $"room:{id}";

    public static string Service(int id) => $"service:{id}";

    public static MemoryCacheEntryOptions Options() => new()
    {
        SlidingExpiration = TimeSpan.FromMinutes(2),
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30),
        Priority = CacheItemPriority.High
    };
}

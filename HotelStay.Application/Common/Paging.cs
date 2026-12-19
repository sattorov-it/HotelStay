using Application.Dtos;

namespace Application.Common;

public static class Paging
{
    public const int DefaultPageSize = 10;
    public const int MaxPageSize = 50;

    /// <summary>Нормализует страницу и размер. Если размер больше 50, возвращает текст ошибки.</summary>
    public static (int PageNumber, int PageSize, string? Error) Normalize(int pageNumber, int pageSize)
    {
        if (pageSize > MaxPageSize)
            return (pageNumber, pageSize, $"PageSize must not exceed {MaxPageSize}.");

        return (Math.Max(1, pageNumber), pageSize < 1 ? DefaultPageSize : pageSize, null);
    }

    public static PagedResultDto<T> ToPage<T>(List<T> items, int totalCount, int pageNumber, int pageSize) => new()
    {
        Items = items,
        TotalCount = totalCount,
        PageNumber = pageNumber,
        PageSize = pageSize,
        TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
    };
}

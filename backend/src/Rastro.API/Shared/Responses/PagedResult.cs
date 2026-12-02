using System.Text.Json.Serialization;

namespace Rastro.API.Shared.Responses;

/// <summary>
/// Standard paginated response matching frontend Paginado&lt;T&gt; contract.
/// </summary>
public sealed class PagedResult<T>
{
    [JsonPropertyName("items")]
    public required IReadOnlyList<T> Items { get; init; }

    [JsonPropertyName("total")]
    public required int Total { get; init; }

    [JsonPropertyName("pagina")]
    public required int Page { get; init; }

    [JsonPropertyName("tamanoPagina")]
    public required int PageSize { get; init; }

    public static PagedResult<T> Create(IReadOnlyList<T> items, int total, int page, int pageSize) =>
        new()
        {
            Items = items,
            Total = total,
            Page = page,
            PageSize = pageSize
        };
}

/// <summary>
/// Normalized pagination query parameters with safe bounds.
/// </summary>
public sealed class PaginationQuery
{
    private const int DefaultPageSize = 20;
    private const int MaxPageSize = 100;

    public int Pagina { get; init; } = 1;
    public int TamanoPagina { get; init; } = DefaultPageSize;

    public int NormalizedPage => Pagina < 1 ? 1 : Pagina;
    public int NormalizedPageSize => TamanoPagina < 1 ? DefaultPageSize : Math.Min(TamanoPagina, MaxPageSize);
    public int Skip => (NormalizedPage - 1) * NormalizedPageSize;
}

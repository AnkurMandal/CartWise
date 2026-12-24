namespace CartWise.Api.Dtos;

/// <summary>One page of results, plus the total count so the UI can draw a paginator.</summary>
public record PagedResult<T>(List<T> Items, int Page, int PageSize, int TotalCount);

using System.Text.Json.Serialization;

namespace Emp.Web.ViewModels;

public class PaginationViewModel
{
    [JsonPropertyName("pageSize")] public int PageSize { get; set; }

    [JsonPropertyName("pageNumber")] public int PageNumber { get; set; }

    [JsonPropertyName("totalCount")] public int TotalCount { get; set; }

    [JsonPropertyName("totalPages")] public int TotalPages { get; set; }
}
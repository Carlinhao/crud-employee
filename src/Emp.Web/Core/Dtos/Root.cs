using System.Text.Json.Serialization;

namespace Emp.Web.Core.Dtos;

public class Root
{
    [JsonPropertyName("employees")] public List<EmployeeViewModelDto>? Employees { get; set; }

    [JsonPropertyName("pagination")] public Pagination? Pagination { get; set; }
}

public class EmployeeViewModelDto
{
    [JsonPropertyName("name")] public string? Name { get; set; }
    
    [JsonPropertyName("id")] public int Id { get; set; }

    [JsonPropertyName("idDepartment")] public int IdDepartament { get; set; }

    [JsonPropertyName("idOccupation")] public int IdOccupation { get; set; }

    [JsonPropertyName("gender")] public char? Gender { get; set; }

    [JsonPropertyName("active")] public bool Active { get; set; }
}

public class Pagination
{
    [JsonPropertyName("pageNumber")] public int PageNumber { get; set; }

    [JsonPropertyName("pageSize")] public int PageSize { get; set; }

    [JsonPropertyName("totalCount")] public int TotalCount { get; set; }

    [JsonPropertyName("totalPages")] public int TotalPages { get; set; }
}
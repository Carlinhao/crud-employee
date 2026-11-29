using System.Text.Json.Serialization;

namespace Emp.Web.ViewModels;

public class DepartmentViewModel
{
    [JsonPropertyName("id")]
    public int IdDepartment { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; }
    
    [JsonPropertyName("manager")]
    public int Manager { get; set; }
    
    [JsonPropertyName("description")]
    public string Description { get; set; }
}
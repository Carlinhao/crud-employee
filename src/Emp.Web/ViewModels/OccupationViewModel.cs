using System.Text.Json.Serialization;

namespace Emp.Web.ViewModels;

public class OccupationViewModel
{
    [JsonPropertyName("idOccupation")]
    public int IdOccupation { get; set; }
    
    [JsonPropertyName("nomOccupation")]
    public string? NameOccupation { get; set; }
    
    [JsonPropertyName("levelOccupation")]
    public string? LevelOccupation { get; set; }
}

public class Data<T> 
{
    [JsonPropertyName("data")] 
    public T Value { get; set; }
}
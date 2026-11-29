using System.Collections.Generic;
using System.Text.Json.Serialization;
using employers.domain.Entities.Departament;

namespace employers.domain.Responses;

public class DepartamentResponse
{
    [JsonPropertyName("departments")] public List<DepartmentEntity> Departaments { get; set; }
}
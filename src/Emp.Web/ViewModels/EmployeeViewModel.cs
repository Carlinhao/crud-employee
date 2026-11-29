using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Emp.Web.ViewModels;

public class EmployeeViewModel
{
    [Required] [Display(Name = "Name")] 
    public string Name { get; set; }

    public int Id { get; set; }

    [Required]
    [JsonPropertyName("idDepartment")]
    public int IdDepartment { get; set; }

    [Required]
    [JsonPropertyName("idOccupation")]
    public int IdOccupation { get; set; }

    [Required] public char? Gender { get; set; }

    [Required] public bool Active { get; set; }

    private PaginationViewModel? PaginationViewModel { get; set; }
}
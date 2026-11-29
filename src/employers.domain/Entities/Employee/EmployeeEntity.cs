using System.Text.Json.Serialization;
using FluentValidation;

namespace employers.domain.Entities.Employee;

public class EmployeeEntity : EntityBase
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int IdDepartment { get; set; }
    public int IdOccupation { get; set; }
    public char Gender { get; set; }
    public bool Active { get; set; }

    [JsonIgnore] public int TotalRows { get; set; }
}

public class EmployerEntityValidator : AbstractValidator<EmployeeEntity>
{
    public EmployerEntityValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Id is empty")
            .NotNull()
            .WithMessage("Id is null");

        RuleFor(x => x.IdDepartment)
            .NotEmpty()
            .WithMessage("Id Department is empty")
            .NotNull()
            .WithMessage("Id Department is null");

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Name is empty")
            .NotNull()
            .WithMessage("Name is null");

        RuleFor(x => x.Gender)
            .NotEmpty()
            .WithMessage("Gender is empty")
            .NotNull()
            .WithMessage("Gender is null");
    }
}

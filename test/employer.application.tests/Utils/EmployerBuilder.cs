using employers.domain.Entities.Employee;

namespace employer.application.tests.Utils;

public class EmployerBuilder
{
    private int _id;
    private int _idDepartament;
    private string _name;

    public static EmployerBuilder Novo()
    {
        return new EmployerBuilder();
    }

    public EmployerBuilder WhithId(int id)
    {
        _id = id;
        return this;
    }

    public EmployerBuilder WhithName(string name)
    {
        _name = name;
        return this;
    }

    public EmployerBuilder WhithIdDepartment(int idDepartament)
    {
        _idDepartament = idDepartament;
        return this;
    }

    public EmployeeEntity Build()
    {
        var employer = new EmployeeEntity { Id = _id, IdDepartment = _idDepartament, Name = _name };
        return employer;
    }
}
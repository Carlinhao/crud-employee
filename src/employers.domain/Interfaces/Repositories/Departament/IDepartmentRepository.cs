using System.Collections.Generic;
using System.Threading.Tasks;
using employers.domain.Entities.Departament;
using employers.domain.Requests;

namespace employers.domain.Interfaces.Repositories.Departament;

public interface IDepartmentRepository
{
    Task<DepartmentEntity> GetById(object id);
    Task<IEnumerable<DepartmentEntity>> GetAll();
    Task<int?> InsertAsync(DepartmentRequest request);
}
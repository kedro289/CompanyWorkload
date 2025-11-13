using CompanyWorkload.Domain.DTO.Departments;

namespace CompanyWorkload.BusinessLogic.Interfaces;

public interface IDepartmentService : ICrudService<DepartmentReadDto, DepartmentCreateDto, DepartmentUpdateDto>
{
}

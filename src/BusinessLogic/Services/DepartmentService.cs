using CompanyWorkload.BusinessLogic.Interfaces;
using CompanyWorkload.DataAccess.Interfaces;
using CompanyWorkload.DataAccess.Wrapper;
using CompanyWorkload.Domain.DTO.Departments;
using CompanyWorkload.Domain.Entities;

namespace CompanyWorkload.BusinessLogic.Services;

public class DepartmentService
    : CrudService<Department, DepartmentReadDto, DepartmentCreateDto, DepartmentUpdateDto>,
      IDepartmentService
{
    public DepartmentService(IDepartmentRepository repository, IRepositoryWrapper wrapper)
        : base(repository, wrapper)
    {
    }

    protected override DepartmentReadDto MapToReadDto(Department d) =>
        new(d.Id, d.Name);

    protected override Department MapFromCreateDto(DepartmentCreateDto dto) =>
        new() { Name = dto.Name };

    protected override void MapFromUpdateDto(DepartmentUpdateDto dto, Department d)
    {
        d.Name = dto.Name;
    }
}

using CompanyWorkload.BusinessLogic.Interfaces;
using CompanyWorkload.Domain.DTO.Departments;
using Microsoft.AspNetCore.Mvc;

namespace CompanyWorkload.Api.Controllers;

/// <summary>CRUD по подразделениям</summary>
[ApiController]
[Route("api/[controller]")]
public class DepartmentsController 
    : BaseCrudController<DepartmentReadDto, DepartmentCreateDto, DepartmentUpdateDto>
{
    public DepartmentsController(IDepartmentService service) : base(service)
    {
    }
}

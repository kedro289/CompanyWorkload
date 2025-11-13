using CompanyWorkload.DataAccess.Models;
using CompanyWorkload.Domain.Entities;

namespace CompanyWorkload.DataAccess.Repositories;

public class DepartmentRepository : RepositoryBase<Department>, Interfaces.IDepartmentRepository
{
    public DepartmentRepository(CompanyWorkloadDbContext db) : base(db) { }
}

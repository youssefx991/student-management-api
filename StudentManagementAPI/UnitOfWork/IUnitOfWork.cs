using StudentManagementAPI.Models;
using StudentManagementAPI.Repositories;

namespace StudentManagementAPI.UnitOfWork
{
    public interface IUnitOfWork
    {
        public IGenericRepo<Department> DepartmentRepo { get; }
        public IGenericRepo<Student> StudentRepo { get; }
        public Task<int> SaveAsync(CancellationToken cancellationToken = default);
    }
}

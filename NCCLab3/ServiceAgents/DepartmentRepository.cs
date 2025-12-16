using System.Collections.Generic;

namespace NCCLab3.Models
{
    public interface IDepartmentRepository
    {
        IEnumerable<DepartmentModel> GetAll();
        DepartmentModel GetById(int id);
        void Add(DepartmentModel department);
        void Update(DepartmentModel department);
        void Delete(int id);
    }

    public class DepartmentRepository : IDepartmentRepository
    {
        // In-memory storage (kept alive via Singleton)
        private readonly List<DepartmentModel> _departments;

        public DepartmentRepository()
        {
            _departments = new List<DepartmentModel>
            {
                new DepartmentModel { Id = 1, Name = "Human Resources", Location = "Building A" },
                new DepartmentModel { Id = 2, Name = "Finance", Location = "Building B" },
                new DepartmentModel { Id = 3, Name = "IT", Location = "Building C" }
            };
        }

        public IEnumerable<DepartmentModel> GetAll() => _departments;

        public DepartmentModel GetById(int id) =>
            _departments.FirstOrDefault(d => d.Id == id);

        public void Add(DepartmentModel department)
        {
            if (_departments.Any())
                department.Id = _departments.Max(d => d.Id) + 1;
            else
                department.Id = 1;

            _departments.Add(department);
        }

        public void Update(DepartmentModel department)
        {
            var existing = GetById(department.Id);
            if (existing != null)
            {
                existing.Name = department.Name;
                existing.Location = department.Location;
            }
        }

        public void Delete(int id)
        {
            var dept = GetById(id);
            if (dept != null)
                _departments.Remove(dept);
        }
    }
}

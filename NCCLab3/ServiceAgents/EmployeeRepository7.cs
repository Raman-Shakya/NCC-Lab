using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace NCCLab3.Models
{
    public interface IEmployeeRepository7
    {
        IEnumerable<EmployeeDepartmentModel> GetAll();
        EmployeeDepartmentModel GetById(int id);
        void Add(EmployeeDepartmentModel employee);
        void Update(EmployeeDepartmentModel employee);
        void Delete(int id);
    }
    public class EmployeeRepository7 : IEmployeeRepository7
    {
        private readonly string _connectionString =
            "Server=RAMAN\\SQLEXPRESS;Database=ncc_lab;Trusted_Connection=True;TrustServerCertificate=True;";
        private EmployeeContext _empContext = new EmployeeContext();
        public IEnumerable<EmployeeDepartmentModel> GetAll()
        {
            IEnumerable<EmployeeDepartmentModel> employees = _empContext.Employees.ToList();
            return employees;
        }

        public EmployeeDepartmentModel GetById(int id)
        {
            return _empContext.Employees
                  .FirstOrDefault(emp => emp.Id == id);
        }

        public void Add(EmployeeDepartmentModel employee)
        {
            EmployeeDepartmentModel _emp = new EmployeeDepartmentModel
            {
                Name = employee.Name,
                Department = employee.Department,
                Salary = employee.Salary
            };
            _empContext.Employees.Add(_emp);
            _empContext.SaveChanges();
        }

        public void Update(EmployeeDepartmentModel employee)
        {
            var emp = _empContext.Employees.Find(employee.Id);
            emp.Name = employee.Name;
            emp.Department = employee.Department;
            emp.Salary = employee.Salary;
            _empContext.SaveChanges();
        }

        public void Delete(int id)
        {
            _empContext.Employees.Remove(_empContext.Employees.Find(id));
            _empContext.SaveChanges();
        }
    }
}
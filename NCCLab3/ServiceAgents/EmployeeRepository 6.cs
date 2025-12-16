using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace NCCLab3.Models
{
    public interface IEmployeeRepository6
    {
        IEnumerable<EmployeeDepartmentModel> GetAll();
        EmployeeDepartmentModel GetById(int id);
        void Add(EmployeeDepartmentModel employee);
        void Update(EmployeeDepartmentModel employee);
        void Delete(int id);
    }
    public class EmployeeRepository6 : IEmployeeRepository6
    {
        private readonly string _connectionString =
            "Server=RAMAN\\SQLEXPRESS;Database=ncc_lab;Trusted_Connection=True;TrustServerCertificate=True;";

        public IEnumerable<EmployeeDepartmentModel> GetAll()
        {
            List<EmployeeDepartmentModel> employees = new List<EmployeeDepartmentModel>();
            
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT Id, Name, Department, Salary FROM Employee";

                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    employees.Add(new EmployeeDepartmentModel
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Name = reader["Name"].ToString() ?? "",
                        Department = reader["Department"].ToString() ?? "",
                        Salary = Convert.ToInt32(reader["Salary"])
                    });
                }
            }

            return employees;
        }

        public EmployeeDepartmentModel GetById(int id)
        {
            EmployeeDepartmentModel employee = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT Id, Name, Department, Salary FROM Employee WHERE Id = @Id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    employee = new EmployeeDepartmentModel
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Name = reader["Name"].ToString() ?? "",
                        Department = reader["Department"].ToString() ?? "",
                        Salary = Convert.ToInt32(reader["Salary"])
                    };
                }
            }

            return employee;
        }

        public void Add(EmployeeDepartmentModel employee)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"INSERT INTO Employee (Id, Name, Department, Salary) 
                                 VALUES (@Id, @Name, @Department, @Salary)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Id", employee.Id);
                cmd.Parameters.AddWithValue("@Name", employee.Name);
                cmd.Parameters.AddWithValue("@Department", employee.Department);
                cmd.Parameters.AddWithValue("@Salary", employee.Salary);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(EmployeeDepartmentModel employee)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"UPDATE Employee
                                 SET Name = @Name, Department = @Department, Salary = @Salary 
                                 WHERE Id = @Id";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Id", employee.Id);
                cmd.Parameters.AddWithValue("@Name", employee.Name);
                cmd.Parameters.AddWithValue("@Department", employee.Department);
                cmd.Parameters.AddWithValue("@Salary", employee.Salary);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "DELETE FROM Employee WHERE Id = @Id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
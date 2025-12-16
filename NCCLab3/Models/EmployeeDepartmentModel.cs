//using System.ComponentModel.DataAnnotations;

//namespace NCCLab3.Models
//{
//    public class EmployeeDepartmentModel : EmployeeModel
//    {
//        public string Department { get; set; }
//    }
//}


using System.ComponentModel.DataAnnotations;

namespace NCCLab3.Models
{
    public class EmployeeDepartmentModel
    {
        [Required(ErrorMessage = "ID is required")]
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Department Name required")]
        public string Department { get; set; }
        [Required(ErrorMessage = "Salary is required")]
        public int Salary { get; set; }
    }
}

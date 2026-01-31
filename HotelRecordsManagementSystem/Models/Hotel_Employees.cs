using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelRecordManagementSystem.Models
{
    public class Hotel_Employees
    {
        [Column("Employee_ID")]
        public int ID { get; set; }

        [Required, Column("CFname", TypeName = "varchar(50)")]
        public string FirstName { get; set; }

        [Required, Column("CLName", TypeName = "varchar(50)")]
        public string LastName { get; set; }

        [Required]
        public int EmployeeAge { get; set; }

        [Required, Column("EmployeeGender", TypeName = "varchar(10)")]
        public string Gender { get; set; }

        [Required, Column("Department")]
        public int DepartmentID { get; set; }

        [Required, Column("Hired_Date")]
        [DataType(DataType.Date)]
        public DateOnly HiredDate { get; set; }
    }
}

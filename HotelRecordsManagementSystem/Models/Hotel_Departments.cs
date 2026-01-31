using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelRecordManagementSystem.Models
{
    public class Hotel_Departments
    {
        [Column("Department_ID")]
        public int ID { get; set; }

        [Required, Column("DepartmentName", TypeName = "varchar(50)")]
        public string Department { get; set; }

        [Required, Column("Description", TypeName = "varchar(50)")]
        public string Description { get; set; }
    }
}

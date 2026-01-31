using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelRecordManagementSystem.Models
{
    public class Hotel_UserAccounts
    {
        [Key]
        [Column("ID")]
        public int UserID { get; set; }

        [Required, Column(TypeName = "varchar(50)")]
        public string Username { get; set; }

        [Required, Column(TypeName = "varchar(64)")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required]
        public int EmployeeID { get; set; }

    }
}

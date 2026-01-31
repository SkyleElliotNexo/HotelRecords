using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelRecordManagementSystem.Models
{
    public class Customers
    {
        [ Column("Customer_ID")]
        public int ID {  get; set; }

        [Required, Column("CFName", TypeName = "varchar(50)")]
        public string FirstName { get; set; }

        [Required, Column("CLName", TypeName = "varchar(50)")]
        public string LastName { get; set; }

        [Column("Email", TypeName = "varchar(50)")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [Required, Column("Number", TypeName = "varchar(11)")]
        [DataType(DataType.PhoneNumber)]
        public string ContactNumber { get; set; }

        [Column("Check_In", TypeName = "datetime")]
        [DataType(DataType.DateTime)]
        public DateTime CheckIn {  get; set; }

        [Column("Check_Out", TypeName = "datetime")]
        [DataType(DataType.DateTime)]
        public DateTime CheckOut { get; set; }

        [Required, Column("Room_Number")]
        public int RoomNumber { get; set; }
    }
}

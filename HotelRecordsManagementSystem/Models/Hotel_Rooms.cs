using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelRecordManagementSystem.Models
{
    public class Hotel_Rooms
    {
        [Column("Room_ID")]
        public int ID { get; set; }

        [Required]
        public int RoomNumber { get; set; }

        [Column("OccupationStatus", TypeName = "varchar(15)")]
        public string OccupationStatus { get; set; }
    }
}

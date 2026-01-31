using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HotelRecordManagementSystem.Models;

namespace HotelRecordsManagementSystem.Data
{
    public class HotelRecordsManagementSystemContext : DbContext
    {
        public HotelRecordsManagementSystemContext (DbContextOptions<HotelRecordsManagementSystemContext> options)
            : base(options)
        {
        }

        public DbSet<HotelRecordManagementSystem.Models.Customers> Customers { get; set; } = default!;
        public DbSet<HotelRecordManagementSystem.Models.Hotel_Departments> Hotel_Departments { get; set; } = default!;
        public DbSet<HotelRecordManagementSystem.Models.Hotel_Employees> Hotel_Employees { get; set; } = default!;
        public DbSet<HotelRecordManagementSystem.Models.Hotel_Rooms> Hotel_Rooms { get; set; } = default!;
        public DbSet<HotelRecordManagementSystem.Models.Hotel_UserAccounts> Hotel_UserAccounts { get; set; } = default!;
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using HotelRecordManagementSystem.Models;
using HotelRecordsManagementSystem.Data;

namespace HotelRecordsManagementSystem.Pages.EmployeeRecords
{
    public class DetailsModel : PageModel
    {
        private readonly HotelRecordsManagementSystem.Data.HotelRecordsManagementSystemContext _context;

        public DetailsModel(HotelRecordsManagementSystem.Data.HotelRecordsManagementSystemContext context)
        {
            _context = context;
        }

        public Hotel_Employees Hotel_Employees { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hotel_employees = await _context.Hotel_Employees.FirstOrDefaultAsync(m => m.ID == id);
            if (hotel_employees == null)
            {
                return NotFound();
            }
            else
            {
                Hotel_Employees = hotel_employees;
            }
            return Page();
        }
    }
}

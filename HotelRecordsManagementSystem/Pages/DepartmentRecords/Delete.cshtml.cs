using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using HotelRecordManagementSystem.Models;
using HotelRecordsManagementSystem.Data;

namespace HotelRecordsManagementSystem.Pages.DepartmentRecords
{
    public class DeleteModel : PageModel
    {
        private readonly HotelRecordsManagementSystem.Data.HotelRecordsManagementSystemContext _context;

        public DeleteModel(HotelRecordsManagementSystem.Data.HotelRecordsManagementSystemContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Hotel_Departments Hotel_Departments { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hotel_departments = await _context.Hotel_Departments.FirstOrDefaultAsync(m => m.ID == id);

            if (hotel_departments == null)
            {
                return NotFound();
            }
            else
            {
                Hotel_Departments = hotel_departments;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hotel_departments = await _context.Hotel_Departments.FindAsync(id);
            if (hotel_departments != null)
            {
                Hotel_Departments = hotel_departments;
                _context.Hotel_Departments.Remove(Hotel_Departments);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}

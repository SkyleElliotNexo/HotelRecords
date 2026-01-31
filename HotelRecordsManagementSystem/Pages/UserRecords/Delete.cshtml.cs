using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using HotelRecordManagementSystem.Models;
using HotelRecordsManagementSystem.Data;

namespace HotelRecordsManagementSystem.Pages.UserRecords
{
    public class DeleteModel : PageModel
    {
        private readonly HotelRecordsManagementSystem.Data.HotelRecordsManagementSystemContext _context;

        public DeleteModel(HotelRecordsManagementSystem.Data.HotelRecordsManagementSystemContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Hotel_UserAccounts Hotel_UserAccounts { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hotel_useraccounts = await _context.Hotel_UserAccounts.FirstOrDefaultAsync(m => m.UserID == id);

            if (hotel_useraccounts == null)
            {
                return NotFound();
            }
            else
            {
                Hotel_UserAccounts = hotel_useraccounts;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hotel_useraccounts = await _context.Hotel_UserAccounts.FindAsync(id);
            if (hotel_useraccounts != null)
            {
                Hotel_UserAccounts = hotel_useraccounts;
                _context.Hotel_UserAccounts.Remove(Hotel_UserAccounts);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}

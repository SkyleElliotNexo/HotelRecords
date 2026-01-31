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
    public class DetailsModel : PageModel
    {
        private readonly HotelRecordsManagementSystem.Data.HotelRecordsManagementSystemContext _context;

        public DetailsModel(HotelRecordsManagementSystem.Data.HotelRecordsManagementSystemContext context)
        {
            _context = context;
        }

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
    }
}

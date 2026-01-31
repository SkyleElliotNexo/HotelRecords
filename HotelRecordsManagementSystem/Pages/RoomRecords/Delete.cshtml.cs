using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using HotelRecordManagementSystem.Models;
using HotelRecordsManagementSystem.Data;

namespace HotelRecordsManagementSystem.Pages.RoomRecords
{
    public class DeleteModel : PageModel
    {
        private readonly HotelRecordsManagementSystem.Data.HotelRecordsManagementSystemContext _context;

        public DeleteModel(HotelRecordsManagementSystem.Data.HotelRecordsManagementSystemContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Hotel_Rooms Hotel_Rooms { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hotel_rooms = await _context.Hotel_Rooms.FirstOrDefaultAsync(m => m.ID == id);

            if (hotel_rooms == null)
            {
                return NotFound();
            }
            else
            {
                Hotel_Rooms = hotel_rooms;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hotel_rooms = await _context.Hotel_Rooms.FindAsync(id);
            if (hotel_rooms != null)
            {
                Hotel_Rooms = hotel_rooms;
                _context.Hotel_Rooms.Remove(Hotel_Rooms);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}

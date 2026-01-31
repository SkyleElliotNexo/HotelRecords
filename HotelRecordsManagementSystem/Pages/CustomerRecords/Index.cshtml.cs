using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using HotelRecordManagementSystem.Models;
using HotelRecordsManagementSystem.Data;

namespace HotelRecordsManagementSystem.Pages.CustomerRecords
{
    public class IndexModel : PageModel
    {
        private readonly HotelRecordsManagementSystem.Data.HotelRecordsManagementSystemContext _context;

        public IndexModel(HotelRecordsManagementSystem.Data.HotelRecordsManagementSystemContext context)
        {
            _context = context;
        }

        public IList<Customers> Customers { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Customers = await _context.Customers.ToListAsync();
        }
    }
}

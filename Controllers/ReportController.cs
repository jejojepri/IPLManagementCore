using IPLManagementCore.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace IPLManagementCore.Controllers
{
    public class ReportController : Controller
    {
        private readonly AppDbContext _db;

        public ReportController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var data = _db.Payments
                .Include(p => p.Resident)
                .Where(x => x.Status == "Approved")
                .GroupBy(x => x.Resident)
                .Select(x => new
                {
                    ResidentName = x.Key != null ? x.Key.Name : string.Empty,
                    Total = x.Sum(p => p.TotalAmount)
                })
                .ToList();

            return View(data);
        }
    }
}

using IPLManagementCore.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace IPLManagementCore.Controllers
{
    public class DashboardController : Controller
    {
        private readonly AppDbContext _db;

        public DashboardController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            ViewBag.TotalResidents = _db.Residents.Count();
            ViewBag.TotalUsers = _db.Users.Count();
            ViewBag.Outstanding = _db.Bills.Where(x => !x.IsPaid).Sum(x => x.Amount + x.Penalty);
            ViewBag.MonthlyIncome = _db.Payments
                .Where(x => x.Status == "Approved" && x.PaymentDate.Month == DateTime.Now.Month && x.PaymentDate.Year == DateTime.Now.Year)
                .Sum(x => x.TotalAmount);
            ViewBag.SignedUser = HttpContext.Session.GetString("SignedUser") ?? "Guest";
            ViewBag.SignedUserRole = HttpContext.Session.GetString("SignedUserRole") ?? string.Empty;

            return View();
        }
    }
}

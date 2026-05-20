using IPLManagementCore.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace IPLManagementCore.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _db;

        public AccountController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            var user = _db.Users.FirstOrDefault(u => u.Username == username && u.IsActive);
            if (user != null && user.PasswordHash == password)
            {
                HttpContext.Session.SetString("SignedUser", user.Username);
                HttpContext.Session.SetString("SignedUserRole", user.Role ?? string.Empty);
                HttpContext.Session.SetInt32("SignedUserId", user.Id);
                return RedirectToAction("Index", "Dashboard");
            }

            ViewBag.Error = "Login gagal";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        public IActionResult Profile()
        {
            var userId = HttpContext.Session.GetInt32("SignedUserId");
            if (!userId.HasValue)
            {
                return RedirectToAction("Login");
            }

            var user = _db.Users.FirstOrDefault(u => u.Id == userId.Value);
            if (user == null)
            {
                return RedirectToAction("Login");
            }

            var resident = _db.Residents.FirstOrDefault(r => r.UserId == user.Id);
            ViewBag.Resident = resident;
            return View(user);
        }

        [HttpPost]
        public IActionResult Profile(string email, string phone, string block, DateTime? moveInDate)
        {
            var userId = HttpContext.Session.GetInt32("SignedUserId");
            if (!userId.HasValue)
            {
                return RedirectToAction("Login");
            }

            var user = _db.Users.FirstOrDefault(u => u.Id == userId.Value);
            if (user == null)
            {
                return RedirectToAction("Login");
            }

            user.Email = email;
            user.Phone = phone;
            _db.SaveChanges();

            var resident = _db.Residents.FirstOrDefault(r => r.UserId == user.Id);
            if (resident != null && moveInDate.HasValue)
            {
                resident.Block = block;
                resident.MoveInDate = moveInDate.Value;
                _db.SaveChanges();
            }

            ViewBag.Message = "Profil berhasil diperbarui.";
            ViewBag.Resident = resident;
            return View(user);
        }

        public IActionResult History()
        {
            var userId = HttpContext.Session.GetInt32("SignedUserId");
            if (!userId.HasValue)
            {
                return RedirectToAction("Login");
            }

            var resident = _db.Residents.Include(r => r.Payments).FirstOrDefault(r => r.UserId == userId.Value);
            if (resident == null)
            {
                ViewBag.Error = "Data warga tidak ditemukan.";
                return View(Enumerable.Empty<IPLManagementCore.Models.Payment>());
            }

            var payments = _db.Payments
                .Where(p => p.ResidentId == resident.Id)
                .OrderByDescending(p => p.PaymentDate)
                .ToList();

            ViewBag.Resident = resident;
            return View(payments);
        }
    }
}

using IPLManagementCore.Data;
using IPLManagementCore.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace IPLManagementCore.Controllers
{
    public class PaymentTypeController : Controller
    {
        private readonly AppDbContext _db;

        public PaymentTypeController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var types = _db.PaymentTypes.OrderBy(pt => pt.Name).ToList();
            return View(types);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(string name, bool isMonthly = true)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                ViewBag.Error = "Nama jenis pembayaran wajib diisi.";
                return View();
            }

            var type = new PaymentType
            {
                Name = name.Trim(),
                IsMonthly = isMonthly
            };

            _db.PaymentTypes.Add(type);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}

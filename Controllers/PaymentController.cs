using IPLManagementCore.Data;
using IPLManagementCore.Models;
using IPLManagementCore.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace IPLManagementCore.Controllers
{
    public class PaymentController : Controller
    {
        private readonly AppDbContext _db;
        private readonly NotificationService _notif;

        public PaymentController(AppDbContext db, NotificationService notif)
        {
            _db = db;
            _notif = notif;
        }

        public IActionResult Index()
        {
            var payments = _db.Payments
                .Include(p => p.Resident)
                .ToList();

            return View(payments);
        }

        public IActionResult Create()
        {
            ViewBag.Residents = _db.Residents.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(int residentId, decimal discount = 0, decimal dispensation = 0, IFormFile? proofFile = null)
        {
            var resident = _db.Residents.Find(residentId);
            if (resident == null)
            {
                return NotFound();
            }

            var unpaidBills = _db.Bills
                .Where(b => b.ResidentId == residentId && !b.IsPaid)
                .ToList();

            if (!unpaidBills.Any())
            {
                return RedirectToAction("Index");
            }

            var proofFilePath = string.Empty;
            if (proofFile != null && proofFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(proofFile.FileName)}";
                var fullPath = Path.Combine(uploadsFolder, fileName);
                using var stream = new FileStream(fullPath, FileMode.Create);
                proofFile.CopyTo(stream);
                proofFilePath = $"/uploads/{fileName}";
            }

            var totalAmount = unpaidBills.Sum(b => b.Amount + b.Penalty);
            var payment = new Payment
            {
                ResidentId = residentId,
                PaymentDate = DateTime.Now,
                TotalAmount = totalAmount,
                Discount = discount,
                Dispensation = dispensation,
                ProofFile = proofFilePath,
                Status = "Pending",
                CreatedAt = DateTime.Now
            };

            _db.Payments.Add(payment);
            _db.SaveChanges();

            foreach (var bill in unpaidBills)
            {
                _db.PaymentDetails.Add(new PaymentDetail
                {
                    PaymentId = payment.Id,
                    BillId = bill.Id,
                    Amount = bill.Amount + bill.Penalty
                });

                bill.IsPaid = true;
            }

            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Approve(int id)
        {
            var payment = _db.Payments.Find(id);
            if (payment == null)
            {
                return NotFound();
            }

            payment.Status = "Approved";
            payment.ApprovedDate = DateTime.Now;
            _db.SaveChanges();

            var resident = _db.Residents.Find(payment.ResidentId);
            if (resident != null)
            {
                await _notif.SendPaymentSuccess(
                    resident.Email,
                    resident.Phone,
                    payment.TotalAmount
                );
            }

            return RedirectToAction("Index");
        }
    }
}

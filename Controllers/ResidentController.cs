using IPLManagementCore.Data;
using IPLManagementCore.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;

namespace IPLManagementCore.Controllers
{
    public class ResidentController : Controller
    {
        private readonly AppDbContext _db;

        public ResidentController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            return View(_db.Residents.ToList());
        }

        public IActionResult Create()
        {
            ViewBag.Users = _db.Users.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Resident r)
        {
            r.CreatedAt = DateTime.Now;
            _db.Residents.Add(r);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var resident = _db.Residents.Find(id);
            if (resident == null)
            {
                return NotFound();
            }

            ViewBag.Users = _db.Users.ToList();
            return View(resident);
        }

        [HttpPost]
        public IActionResult Edit(Resident r)
        {
            var resident = _db.Residents.Find(r.Id);
            if (resident == null)
            {
                return NotFound();
            }

            resident.Name = r.Name;
            resident.Block = r.Block;
            resident.MoveInDate = r.MoveInDate;
            resident.Phone = r.Phone;
            resident.Email = r.Email;
            resident.UserId = r.UserId;
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var resident = _db.Residents.Find(id);
            if (resident == null)
            {
                return NotFound();
            }

            _db.Residents.Remove(resident);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
    }

}

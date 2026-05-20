using IPLManagementCore.Data;
using IPLManagementCore.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Linq;

namespace IPLManagementCore.Controllers
{
    public class HousingController : Controller
    {
        private readonly AppDbContext _db;

        public HousingController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            ViewBag.LogoPath = GetSettingValue("CommunityLogoPath");
            ViewBag.CommunityName = GetSettingValue("CommunityName");
            ViewBag.AddressStreet = GetSettingValue("CommunityAddressStreet");
            ViewBag.AddressKelurahan = GetSettingValue("CommunityAddressKelurahan");
            ViewBag.AddressKecamatan = GetSettingValue("CommunityAddressKecamatan");
            ViewBag.AddressCity = GetSettingValue("CommunityAddressCity");
            ViewBag.AddressProvince = GetSettingValue("CommunityAddressProvince");
            return View();
        }

        [HttpPost]
        public IActionResult SaveInfo(string communityName, string street, string kelurahan, string kecamatan, string city, string province)
        {
            SetSettingValue("CommunityName", communityName);
            SetSettingValue("CommunityAddressStreet", street);
            SetSettingValue("CommunityAddressKelurahan", kelurahan);
            SetSettingValue("CommunityAddressKecamatan", kecamatan);
            SetSettingValue("CommunityAddressCity", city);
            SetSettingValue("CommunityAddressProvince", province);
            _db.SaveChanges();
            TempData["Message"] = "Informasi perumahan berhasil diperbarui.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult UploadLogo(IFormFile? logoFile)
        {
            if (logoFile == null || logoFile.Length == 0)
            {
                ViewBag.Error = "Pilih file logo terlebih dahulu.";
                ViewBag.LogoPath = GetSettingValue("CommunityLogoPath");
                ViewBag.CommunityName = GetSettingValue("CommunityName");
                ViewBag.AddressStreet = GetSettingValue("CommunityAddressStreet");
                ViewBag.AddressKelurahan = GetSettingValue("CommunityAddressKelurahan");
                ViewBag.AddressKecamatan = GetSettingValue("CommunityAddressKecamatan");
                ViewBag.AddressCity = GetSettingValue("CommunityAddressCity");
                ViewBag.AddressProvince = GetSettingValue("CommunityAddressProvince");
                return View("Index");
            }

            var extension = Path.GetExtension(logoFile.FileName).ToLowerInvariant();
            if (extension != ".jpg" && extension != ".jpeg" && extension != ".png")
            {
                ViewBag.Error = "Format file tidak valid. Gunakan JPEG atau PNG.";
                ViewBag.LogoPath = _db.Settings.FirstOrDefault(s => s.KeyName == "CommunityLogoPath")?.Value;
                return View("Index");
            }

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "logos");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var fileName = $"community-logo-{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            logoFile.CopyTo(stream);

            var publicPath = $"/uploads/logos/{fileName}";
            var logoSetting = _db.Settings.FirstOrDefault(s => s.KeyName == "CommunityLogoPath");
            if (logoSetting == null)
            {
                logoSetting = new Setting
                {
                    KeyName = "CommunityLogoPath",
                    Value = publicPath
                };
                _db.Settings.Add(logoSetting);
            }
            else
            {
                logoSetting.Value = publicPath;
                _db.Settings.Update(logoSetting);
            }

            _db.SaveChanges();
            ViewBag.Message = "Logo perumahan berhasil diunggah.";
            ViewBag.LogoPath = publicPath;
            ViewBag.CommunityName = GetSettingValue("CommunityName");
            ViewBag.AddressStreet = GetSettingValue("CommunityAddressStreet");
            ViewBag.AddressKelurahan = GetSettingValue("CommunityAddressKelurahan");
            ViewBag.AddressKecamatan = GetSettingValue("CommunityAddressKecamatan");
            ViewBag.AddressCity = GetSettingValue("CommunityAddressCity");
            ViewBag.AddressProvince = GetSettingValue("CommunityAddressProvince");
            return View("Index");
        }

        private string GetSettingValue(string key)
        {
            return _db.Settings.FirstOrDefault(s => s.KeyName == key)?.Value ?? string.Empty;
        }

        private void SetSettingValue(string key, string value)
        {
            var setting = _db.Settings.FirstOrDefault(s => s.KeyName == key);
            if (setting == null)
            {
                _db.Settings.Add(new Setting { KeyName = key, Value = value });
            }
            else
            {
                setting.Value = value;
                _db.Settings.Update(setting);
            }
        }
    }
}

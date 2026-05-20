using IPLManagementCore.Data;
using IPLManagementCore.Services;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace IPLManagementCore.Jobs
{
    public class ReminderJob
    {
        private readonly AppDbContext _db;
        private readonly WhatsAppService _wa;

        public ReminderJob(AppDbContext db, WhatsAppService wa)
        {
            _db = db;
            _wa = wa;
        }

        public async Task SendReminder()
        {
            var bills = _db.Bills
                .Where(x => !x.IsPaid && x.DueDate <= DateTime.Now.AddDays(3))
                .ToList();

            foreach (var b in bills)
            {
                var r = _db.Residents.Find(b.ResidentId);
                if (r != null)
                {
                    await _wa.Send(r.Phone, $"Reminder tagihan Rp {b.Amount}");
                }
            }
        }
    }
}

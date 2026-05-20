using System.Collections.Generic;

namespace IPLManagementCore.Models
{
    public class PaymentType
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsMonthly { get; set; } = true;

        public ICollection<Bill> Bills { get; set; } = new List<Bill>();
    }
}

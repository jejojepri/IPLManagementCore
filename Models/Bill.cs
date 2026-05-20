namespace IPLManagementCore.Models
{
    using System;

    public class Bill
    {
        public int Id { get; set; }
        public int ResidentId { get; set; }
        public int PaymentTypeId { get; set; }
        public int PeriodMonth { get; set; }
        public int PeriodYear { get; set; }
        public decimal Amount { get; set; }
        public decimal Penalty { get; set; } = 0;
        public bool IsPaid { get; set; }
        public DateTime DueDate { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public Resident? Resident { get; set; }
        public PaymentType? PaymentType { get; set; }
    }

}

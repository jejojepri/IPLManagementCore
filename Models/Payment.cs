namespace IPLManagementCore.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    public class Payment
    {
        public int Id { get; set; }
        public int ResidentId { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal Discount { get; set; } = 0;
        public decimal Dispensation { get; set; } = 0;
        public string ProofFile { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        [ForeignKey("ApprovedByUser")]
        public int? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public Resident? Resident { get; set; }
        public User? ApprovedByUser { get; set; }
        public ICollection<PaymentDetail> PaymentDetails { get; set; } = new List<PaymentDetail>();
    }
}

namespace IPLManagementCore.Models
{
    using System;
    using System.Collections.Generic;

    public class Resident
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Block { get; set; } = string.Empty;
        public DateTime MoveInDate { get; set; }
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int? UserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public User? User { get; set; }
        public ICollection<Bill> Bills { get; set; } = new List<Bill>();
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}

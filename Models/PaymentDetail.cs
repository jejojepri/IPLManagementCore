namespace IPLManagementCore.Models
{
    public class PaymentDetail
    {
        public int Id { get; set; }
        public int PaymentId { get; set; }
        public int BillId { get; set; }
        public decimal Amount { get; set; }

        public Payment? Payment { get; set; }
        public Bill? Bill { get; set; }
    }
}

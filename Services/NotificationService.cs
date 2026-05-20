namespace IPLManagementCore.Services
{
    public class NotificationService
    {
        private readonly EmailService _email;
        private readonly WhatsAppService _wa;

        public NotificationService(EmailService email, WhatsAppService wa)
        {
            _email = email;
            _wa = wa;
        }

        public async Task SendPaymentSuccess(string email, string phone, decimal amount)
        {
            string msg = $"Pembayaran Rp {amount} berhasil";

            _email.Send(email, "Pembayaran IPL", msg);
            await _wa.Send(phone, msg);
        }
    }
}

namespace IPLManagementCore.Services

{
    using System.Net;
    using System.Net.Mail;

    public class EmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public void Send(string to, string subject, string message)
        {
            var smtp = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                Credentials = new NetworkCredential("email@gmail.com", "password"),
                EnableSsl = true
            };

            smtp.Send("email@gmail.com", to, subject, message);
        }

    }
}

namespace IPLManagementCore.Services
{
    public class WhatsAppService
    {
        private readonly IConfiguration _config;

        public WhatsAppService(IConfiguration config)
        {
            _config = config;
        }

        public async Task Send(string phone, string message)
        {
            using var client = new HttpClient();

            client.DefaultRequestHeaders.Add("Authorization", "TOKEN");

            var content = new FormUrlEncodedContent(new[]
            {
            new KeyValuePair<string,string>("target", phone),
            new KeyValuePair<string,string>("message", message)
        });

            await client.PostAsync("https://api.fonnte.com/send", content);
        }
    }
}

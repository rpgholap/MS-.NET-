using System.Net;
using System.Net.Mail;
using WebApplication2.Enums;

namespace WebApplication2.Services
{
    public class Emailotp : IEmailOtp
    {
        private readonly IConfiguration _config;

        public Emailotp(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendOtpEmail(string toEmail, string otp)
        {
            var fromEmail = "saurabhwalanj17203@gmail.com";
            var password = "oygtlpskjwkzlpjf";

            var message = new MailMessage();
            message.From = new MailAddress(fromEmail, "Ration Distribution System");
            message.To.Add(toEmail);
            message.Subject = "Ration Distribution OTP";
            message.Body = $@"
                Your OTP for ration distribution is: {otp}

                This OTP is valid for 5 minutes.
                Do not share this OTP.
            ";

            var smtp = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                EnableSsl = true,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(fromEmail, password)
            };

            await smtp.SendMailAsync(message);
        }



        public async Task SendDistributionReceiptEmail(
            string toEmail,
            List<(GrainType grain, double quantity)> distributions,
            string shopName,
            string month
        )
        {
            var fromEmail = "saurabhwalanj17203@gmail.com";
            var password = "oygtlpskjwkzlpjf";

            var message = new MailMessage();
            message.From = new MailAddress(fromEmail, "Ration Distribution System");
            message.To.Add(toEmail);
            message.Subject = "Ration Distribution Successful";

            var distributionsText = string.Join("\n", distributions.Select(d => $"                    Grain Type: {d.grain}\n                    Quantity: {d.quantity} kg\n"));

            message.Body = $@"
                Dear Citizen,

                    Your ration has been successfully distributed.

                    Month: {month}
                    Shop: {shopName}
{distributionsText}
                    Thank you for using the RationSahayata Portal.

                   — RationSahayata Portal";
           

            var smtp = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                EnableSsl = true,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(fromEmail, password)
            };

            await smtp.SendMailAsync(message);
        }

    }
}

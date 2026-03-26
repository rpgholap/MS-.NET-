using WebApplication2.Enums;

namespace WebApplication2.Services
{
    public interface IEmailOtp
    {
        Task SendOtpEmail(string toEmail, string otp);
        Task SendDistributionReceiptEmail(
            string toEmail,
            List<(GrainType grain, double quantity)> distributions,
            string shopName,
            string month
        );
    }
}

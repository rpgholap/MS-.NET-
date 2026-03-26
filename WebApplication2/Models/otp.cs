namespace WebApplication2.Models
{
    public class otp
    {
        public int Id { get; set; }

        public int ShopkeeperId { get; set; }
        public string CitizenEmail { get; set; }  

        public string CardNumber { get; set; }
        public string Otp { get; set; }

        public DateTime ExpiryTime { get; set; }

        public bool IsUsed { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}

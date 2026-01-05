namespace Koosha.Models
{
    public class Wallet
    {
        public int Id { get; set; }
        public int Amount { get; set; }
        public User User { get; set; }
        public int UserId { get; set; }


    }
}

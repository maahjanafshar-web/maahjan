namespace Koosha.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int Total {  get; set; }
        public string Code { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
    }
}

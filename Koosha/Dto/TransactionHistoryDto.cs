namespace Koosha.Dto
{
    public class TransactionHistoryDto
    {
        public int Id { get; set; }
        public DateTime CreationDate { get; set; }
        public int Amount { get; set; }

        public string Description { get; set; }

        public int UserId { get; set; }

        public string UsersName { get; set; }
    }
}

using Koosha.Models;
using System.Text;

namespace Koosha.Dto
{
    public class WalletDto
    {
        public int Id { get; set; }
        public int Amount { get; set; }

        public int UserId { get; set; }

        public string UsersName { get; set; }

        public List<UserDto> Users { get; set; }
        public WalletDto() 
        {
            Users = new List<UserDto>();
        }
       





    }
}

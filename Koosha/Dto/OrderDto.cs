using Koosha.Models;

namespace Koosha.Dto
{
    public class OrderDto
    {
        public int Id { get; set; }
        public int Total { get; set; }
        public string Code { get; set; }
        public int UserId { get; set; }
        public string UsersName { get; set; }
        public string UsersPhone { get; set; }
        public List<UserDto> Users { get; set; }
       

        public OrderDto()
        { 
            Users = new List<UserDto>();
        }
    }
}

using AutoMapper;
using Koosha.Models;

namespace Koosha.Dto
{
    public class AuthoMapperProfile: Profile
    {
        public AuthoMapperProfile()
        {

            CreateMap<Category, CategoryDto>().ReverseMap();
            CreateMap<Product, ProductDto>().ReverseMap();
            CreateMap<User, UserDto>().ReverseMap();
            CreateMap<Wallet, WalletDto>().ReverseMap();
            CreateMap<TransactionHistory, TransactionHistoryDto>().ReverseMap();
            CreateMap<Order, OrderDto>().ReverseMap();
            CreateMap<OrderItem, OrderItemDto>().ReverseMap();
           
        }
        
        
        
    }
}

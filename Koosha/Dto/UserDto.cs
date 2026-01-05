using AutoMapper;
using Koosha.Dto;
using Koosha.Models;
using Microsoft.AspNetCore.Mvc;

namespace Koosha.Dto
{
    public class UserDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
      
        public string PhoneNumber { get; set; }
        public string Email { get; set; }

         public int WalletAmount { get; set; }



    }
}



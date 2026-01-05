using AutoMapper;
using Koosha.Dto;
using Koosha.Models;
using Microsoft.AspNetCore.Mvc;
using System.Transactions;

namespace Koosha.Controllers
{
    public class UserController : Controller
    {


        private readonly KooshaDbContext Db;
        private readonly IMapper mapper;

        public UserController(KooshaDbContext db, IMapper mapper)
        {
            Db=db;
            this.mapper=mapper;
        }






        public IActionResult Add()
        {

            return View();
        }





        [HttpPost]


        public IActionResult Add(UserDto dto)
        {
            var model =mapper.Map<User>(dto);

            Db.Users.Add(model);

            Db.SaveChanges();



            var wallet = new Wallet()
            {
                Amount = 10,
                UserId= model.Id,

            };

            Db.Wallets.Add(wallet);
            Db.SaveChanges();


            return RedirectToAction("List");


        }






        public IActionResult List()
        {
            var lst =  Db.Users.ToList();

            var model = new List<UserDto>();

            foreach (var item in lst)
            {
                var Dto = mapper.Map<UserDto>(item);

                var wallet = Db.Wallets.FirstOrDefault(x => x.UserId == item.Id);

                if(wallet != null)
                { 
                    Dto.WalletAmount = wallet.Amount;
                
                }

                model.Add(Dto);
            }

             return View(model);
        
        
        }




        public IActionResult Update(int id)
        {

            var lst = Db.Users.FirstOrDefault(x=>x.Id==id);

            var model = mapper.Map<UserDto>(lst);

            return View(model);

        }




        [HttpPost]

        public IActionResult Update(UserDto dto)
        {

            var model = Db.Users.FirstOrDefault(x=>x.Id==dto.Id);
         

            model.Name= dto.Name;
            model.Email= dto.Email;
           
            model.PhoneNumber= dto.PhoneNumber;

            Db.Users.Update(model);

            Db.SaveChanges();

            return RedirectToAction("List");
        }








        public IActionResult Delete(int Id)
        { 
             var model = Db.Users.FirstOrDefault(x=>x.Id==Id);
             Db.Users.Remove(model);
             Db.SaveChanges();
            return RedirectToAction("List");

        }







        public IActionResult WalletCharge(int UserId)
        { 
            var Wallet = Db.Wallets.FirstOrDefault(x=>x.UserId==UserId);

            var model = mapper.Map<WalletDto>(Wallet);  

            return View(model);

        }



        [HttpPost]


        public IActionResult Walletcharge(WalletDto dto)
        { 
         var Wallet = Db.Wallets.FirstOrDefault( x=>x.Id==dto.Id);

         Wallet.Amount += dto.Amount;
        
         Db.Wallets.Update(Wallet);

         Db.SaveChanges();

            if (dto.Amount < 0)
            {

                var tr = new TransactionHistory()
                {
                    Amount = dto.Amount,
                    CreationDate = DateTime.Now,
                    Description= "کسر از کیف پول ",
                    UserId = dto.UserId,

                };

                Db.TransactionHistories.Add(tr);

                Db.SaveChanges();



            }

            else
            {

                var tr = new TransactionHistory()
                {
                    Amount = dto.Amount,
                    CreationDate = DateTime.Now,
                    Description= "شارژ کیف پول ",
                    UserId = dto.UserId,

                };

                Db.TransactionHistories.Add(tr);

                Db.SaveChanges();




            }



            return RedirectToAction("List");



        }




        public IActionResult TransactionHistoryList(int UserId)
        {
            var transactions = Db.TransactionHistories.Where(x=>x.UserId==UserId).ToList();

            var model = new List<TransactionHistoryDto>();

            foreach (var item in transactions)
            {
            var dto = mapper.Map<TransactionHistoryDto>(item);
            var User = Db.Users.FirstOrDefault(x => x.Id==item.UserId);
                dto.UsersName = User.Name;
                model .Add(dto);
            
            }
        
         return View(model);    
        
        
        }



















    }
}

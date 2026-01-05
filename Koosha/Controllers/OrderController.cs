using AutoMapper;
using Koosha.Dto;
using Koosha.Models;
using Microsoft.AspNetCore.Mvc;

namespace Koosha.Controllers
{
    public class OrderController : Controller
    {

        private readonly KooshaDbContext Db;
        private readonly IMapper mapper;

        public OrderController(KooshaDbContext db, IMapper mapper)
        {
            Db=db;
            this.mapper=mapper;
        }







        public IActionResult Add()
        {

            var model = new OrderDto();
            var Users = Db.Users.ToList();

            model.Users =mapper.Map<List<UserDto>>(Users);


            return View(model);


        }





        [HttpPost]


        public IActionResult Add(OrderDto dto)
        {

            var model = mapper.Map<Order>(dto);
            model.Code = "-O" + 1000 + Db.Orders.Count();

            Db.Orders.Add(model);
            Db.SaveChanges();

            return RedirectToAction("List");


        }




        public IActionResult List()
        {
            var lst = Db.Orders.ToList();
            var model = new List<OrderDto>();

            foreach (var item in lst)
            {
                var dto = mapper.Map<OrderDto>(item);


                var User = Db.Users.FirstOrDefault(c => c.Id==item.UserId);
                dto.UsersName = User.Name;
                dto.UsersPhone = User.PhoneNumber;

                model.Add(dto);


            }



            return View(model);



        }








        public IActionResult Update(int Id)
        {

            var order = Db.Orders.FirstOrDefault(c => c.Id==Id);

            var model = mapper.Map<OrderDto>(order);


            var lst = Db.Users.ToList();
            model.Users= mapper.Map<List<UserDto>>(lst);




            return View(model);


        }


        [HttpPost]


        public IActionResult Update(OrderDto dto)
        {
            var model = Db.Orders.FirstOrDefault(x => x.Id==dto.Id);


           model.Total = dto.Total;
           model.UserId = dto.UserId;



            Db.Orders.Update(model);
            Db.SaveChanges();

            return RedirectToAction("List");

        }








        public IActionResult Delete(int Id)
        {
            var model = Db.Orders.FirstOrDefault(x => x.Id ==Id);


            Db.Orders.Remove(model);
            Db.SaveChanges();
            return RedirectToAction("List");

        }





















    }
}

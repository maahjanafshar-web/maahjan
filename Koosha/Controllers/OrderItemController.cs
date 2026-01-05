using AutoMapper;
using Koosha.Dto;
using Koosha.Models;
using Microsoft.AspNetCore.Mvc;

namespace Koosha.Controllers
{
    public class OrderItemController : Controller
    {

        private readonly KooshaDbContext Db;
        private readonly IMapper mapper;

        public OrderItemController(KooshaDbContext db, IMapper mapper)
        {
            Db=db;
            this.mapper=mapper;
        }





        public IActionResult Add(int OrderId)
        {
            var model = new OrderItemDto();
            model.OrderId= OrderId;
            var Product = Db.Products.Where(x => x.Count>0).ToList();
            model.Products = mapper.Map<List<ProductDto>>(Product);
            return View(model);

        }




        [HttpPost]

        public IActionResult Add(OrderItemDto dto)
        {
            if (dto.Count == 0)
            {
                return RedirectToAction();


            }

            var Product = Db.Products.FirstOrDefault(x => x.Id==dto.ProductId);
            if (dto.Count > Product.Count)
            {
                return RedirectToAction();
            }

            var model = Db.OrderItems.FirstOrDefault(x => x.ProductId==dto.ProductId && x.OrderId==dto.OrderId);

            if (model==null)
            {
                model =mapper.Map<OrderItem>(dto);
                model.Total = dto.Count * Product.Price;
                Db.OrderItems.Add(model);

            }
            else
            {
                model.Count += dto.Count;
                model.Total = model.Count *Product.Price;
                Db.OrderItems.Update(model);

            }

            Product.Count -= dto.Count;

            var Order = Db.Orders.FirstOrDefault(x => x.Id==dto.OrderId);

            Order.Total += model.Total;

            Db.Products.Update(Product);
            Db.Orders.Update(Order);
            Db.SaveChanges();
            return RedirectToAction("List", new { OrderId = dto.OrderId });



        }











        public IActionResult List(int OrderId)
        {
            TempData["oid"] =OrderId;

            var lst = Db.OrderItems.Where(x => x.OrderId == OrderId).ToList();
            var model = new List<OrderItemDto>();
            foreach (var item in lst)
            {
                var dto = mapper.Map<OrderItemDto>(item);
                var Order = Db.Orders.FirstOrDefault(x => x.Id==item.OrderId);
                dto.OrdersCode  = Order.Code;
                var Product = Db.Products.FirstOrDefault(x => x.Id == item.ProductId);
                dto.ProductsName = Product.Name;
                dto.ProductsPrice = Product.Price;

                model.Add(dto);

            }
            return View(model);

        }











        public IActionResult Delete(int Id)
        {
            var model = Db.OrderItems.FirstOrDefault(x => x.Id==Id);

            var Order = Db.Orders.FirstOrDefault(x=>x.Id==model.OrderId);

            Order.Total -= model.Total;
            Db.Orders.Update(Order);

            var Product = Db.Products.FirstOrDefault(x => x.Id==model.ProductId);
            Product.Count += model.Count;
            Db.Products.Update(Product);

            Db.OrderItems.Remove(model);
            Db.SaveChanges();

            return RedirectToAction("List" , new {OrderId = Order.Id});

        }











    }
}

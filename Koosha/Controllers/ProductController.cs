using AutoMapper;
using EfCoreSetUp1618.Tools;
using Koosha.Dto;
using Koosha.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

namespace Koosha.Controllers
{
    public class ProductController : Controller
    {

        private readonly KooshaDbContext Db;
        private readonly IMapper mapper;

        public ProductController(KooshaDbContext db, IMapper mapper)
        {
            Db=db;
            this.mapper=mapper;
        }
        



        public IActionResult Add()
        {

            var model = new ProductDto();
            var lst = Db.Categories.ToList();

          model.Categories =mapper.Map<List<CategoryDto>>(lst);
         

            return View(model);


        }





        [HttpPost]


        public IActionResult Add(ProductDto dto)
        {

            var model = mapper.Map<Product>(dto);

            if (dto.ImageFile != null)
            {
                model.Imagelink =  FileTool.SaveFile(dto.ImageFile, "KooshaImages");
            }

            Db.Products.Add(model);
            Db.SaveChanges();

            return RedirectToAction("List");


        }




        public IActionResult List()
        {
            var lst = Db.Products.ToList();
            var model = new List<ProductDto>();

            foreach (var item in lst)
            {
                var dto = mapper.Map<ProductDto>(item);
             
                var category = Db.Categories.FirstOrDefault(c => c.Id==item.CategoryId);
                dto.CategoriesName= category.Name;

                model.Add(dto);


            }



            return View(model);



        }








        public IActionResult Update(int Id)
        {

            var Product = Db.Products.FirstOrDefault(c => c.Id==Id);

            var model = mapper.Map<ProductDto>(Product);
          

            var lst = Db.Categories.ToList();
            model.Categories= mapper.Map<List<CategoryDto>>(lst);
          
            


            return View(model);


    }


        [HttpPost]


        public IActionResult Update (ProductDto dto)
        {
            var model = Db.Products.FirstOrDefault(x=>x.Id==dto.Id);


            
            model.Name = dto.Name;
            model.Description= dto.Description;
            model.Price= dto.Price;
            model.Count= dto.Count;
            model.CategoryId= dto.CategoryId;


            if (dto.ImageFile != null)
            {
                model.Imagelink =  FileTool.SaveFile(dto.ImageFile, "KooshaImages");
            }

            Db.Products.Update(model);
            Db.SaveChanges();

            return RedirectToAction("List");
        
        }








        public IActionResult Delete (int Id )
        { 
            var model =  Db.Products.FirstOrDefault(x=>x.Id ==Id);


            Db.Products.Remove(model);
            Db.SaveChanges();
            return RedirectToAction("List");

         }









































    }
}

using AutoMapper;
using EfCoreSetUp1618.Tools;
using Koosha.Dto;
using Koosha.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Identity.Client;

namespace Koosha.Controllers
{
    public class CategoryController : Controller
    {
        private readonly KooshaDbContext Db;
        private readonly IMapper mapper;

        public CategoryController(KooshaDbContext db, IMapper mapper)
        {
            Db=db;
            this.mapper=mapper;
        }











        public IActionResult Add()
        {

            return View();
        }


        [HttpPost]

        public IActionResult Add(CategoryDto dto)
        {
            
            var model =mapper.Map<Category>(dto);

            if (dto.ImageFile != null)
            {
                model.ImageLink =  FileTool.SaveFile(dto.ImageFile, "KooshaImages");
            }

            Db.Categories.Add(model);
            Db.SaveChanges();
            return RedirectToAction("List");

        }






        public IActionResult List()
        {
            var lst = Db.Categories.ToList();
            var categories = new List<CategoryDto>();
            foreach (var item in lst)
            {
              var dto = mapper.Map<CategoryDto>(item);
                categories.Add(dto);
            }

            return View(categories);

        }




        public IActionResult Update(int Id)
        { 
           var category = Db.Categories.FirstOrDefault(c => c.Id == Id);
      
            var model = mapper.Map<CategoryDto>(category);

            return View(model);
        
        }



        [HttpPost]

        public IActionResult Update(CategoryDto dto)
        {
            var category = Db.Categories.FirstOrDefault(c => c.Id == dto.Id);

          
            category.Name = dto.Name;
            category.Description = dto.Description;

            Db.Categories.Update(category);
            Db.SaveChanges();
            return RedirectToAction("List");


        }





        public IActionResult Delete(int Id)
        { 
            var model = Db.Categories.FirstOrDefault(x => x.Id == Id);
            Db.Categories.Remove(model);
            Db.SaveChanges();
            return RedirectToAction("List");       
        }







    }
}

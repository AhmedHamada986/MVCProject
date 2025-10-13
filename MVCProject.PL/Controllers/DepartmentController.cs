using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;
using MVCProject.BLL.Interfaces;
using MVCProject.BLL.Repositories;
using MVCProject.DAL.Models;
using MVCProject.PL.Dtos;

namespace MVCProject.PL.Controllers
{
    //MVC Controller
    [Authorize]
    public class DepartmentController : Controller
    {
     
        private readonly IDepartmentRepository _departmentRepository;
        //Ask CLR to Create object from DepartmentRepository 
        public DepartmentController(IDepartmentRepository departmentRepository )
        {
            _departmentRepository = departmentRepository;
        }
        [HttpGet]//Get : 
        public IActionResult Index()
        {
        
           var departments = _departmentRepository.GetAll();
            return View(departments);   
        }
        [HttpGet]
        public IActionResult Create()
        {

            return View();
        }

        [HttpPost]
        public IActionResult Create(CreateDepartmentDto model)
        {
            if (ModelState.IsValid)//server side validation 
            {
                var department = new Department()
                {
                    Code = model.Code,
                    Name = model.Name,
                    CreateAt = model.CreateAt
                };

                var count = _departmentRepository.Add(department);
                if (count > 0)
                {
                    return RedirectToAction(nameof(Index));
                }
            }
            return View(model);
        }
        [HttpGet]
        public IActionResult Details(int? id) {

            if (id is null) return BadRequest("Invalid ID :("); //400
            var department = _departmentRepository.Get(id.Value);
            if (department is null) return NotFound(new { StatusCode=404, message =$"Department with Id :{id}is Not Found " });
            return View(department);
        }
        [HttpGet]
        public IActionResult Edit(int? id) {
            if (id is null) return BadRequest("Invalid ID :("); //400
            var department = _departmentRepository.Get(id.Value);
            if (department is null) return NotFound(new { StatusCode = 404, message = $"Department with Id :{id}is Not Found " });
            return View(department);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([FromRoute] int id, Department department)
        {


            if (ModelState.IsValid)
            {
                if (id != department.Id) return BadRequest("");

                var count = _departmentRepository.Update(department);
                if (count > 0)
                { return RedirectToAction(nameof(Index)); }


            }
            return View(department);
        }

        //[HttpGet]
        //[ValidateAntiForgeryToken]
        //public IActionResult Edit([FromRoute] int id, UpdateDepartmentDto model )
        //{


        //    if (ModelState.IsValid)
        //    {
        //        //if (id != department.Id) return BadRequest("");
        //        var department = new Department()
        //        {
        //            Id = id,
        //            Name = model.Name,
        //            Code = model.Code,
        //            CreateAt = model.CreateAt
        //        }; 
        //        var count = _departmentRepository.Update(department);

        //        if (count > 0)
        //        { return RedirectToAction(nameof(Index)); }


        //    }
        //    return View(model);
        //}
        [HttpGet]
        public IActionResult Delete(int? id ) {

            if (id is null) return BadRequest("Invalid ID  : ");
            var department = _departmentRepository.Get(id.Value);
            if (department is null) return NotFound(new { StatusCode = 404, message = $"Department With id {id} is not valid " });
        return View(department);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete([FromRoute] int id, Department department)
        {



            if (ModelState.IsValid)
            {
                if (id != department.Id) return BadRequest("Invalid ID  :");

                var count = _departmentRepository.Delete(department);
                if (count > 0)
                { return RedirectToAction(nameof(Index)); }


            }
            return View(department);
        }
    }

}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;
using MVCProject.BLL.Interfaces;
using MVCProject.DAL.Models;
using MVCProject.PL.Dtos;

namespace MVCProject.PL.Controllers
{
    [Authorize]
    public class EmployeeController : Controller
    {
        
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IDepartmentRepository _departmentRepository;

        //Ask CLR to Create object from DepartmentRepository 
        public EmployeeController(IEmployeeRepository employeeRepository, IDepartmentRepository departmentRepository)
        {
            _employeeRepository = employeeRepository;
            _departmentRepository = departmentRepository;
        }
        [HttpGet]//Get : 
        public IActionResult Index()
        {

            var empolyees = _employeeRepository.GetAll();
 session5
           

            // Dictionary : 3 Property 
            // 1.ViewData : Transfer Extra Information from Controller(Action) to View 
            //ViewData["Message"] = "Hello From ViewData ";
            // 2.ViewBag  : Transfer Extra Information from Controller (Action )to View 
            ViewBag.Message = "Hello form View Bag";

            // 3.TempData : 
 master
            return View(empolyees);
        }
        [HttpGet]
        public IActionResult Create()
        {
           var department = _departmentRepository.GetAll();
            ViewBag["department"] = department;
            return View(department);
        }

        [HttpPost]
        public IActionResult Create(CreateEmployeeDto model)
        {
            if (ModelState.IsValid)//server side validation 
            {
                var employee = new Employee() {
                   
                   Name = model.Name,
                    Address = model.Address,
                    Age = model.Age,
                    CreatAt = model.CreatAt,
                    HiringDate = model.HiringDate,
                    Email = model.Email,
                    IsActive = model.IsActive,
                    IsDeleted = model.IsDeleted,
                    Phone = model.Phone,
                    Salary = model.Salary
                };

                var count = _employeeRepository.Add(employee);
                if (count > 0)
                {
                    return RedirectToAction(nameof(Index));
                }
            }
            return View(model);
        }
        [HttpGet]
        public IActionResult Details(int? id)
        {

            if (id is null) return BadRequest("Invalid ID :("); //400
            var empolyees = _employeeRepository.Get(id.Value);
            if (empolyees is null) return NotFound(new { StatusCode = 404, message = $"empolyees with Id :{id}is Not Found " });
            return View(empolyees);
        }
        [HttpGet]
        public IActionResult Edit(int? id)
        {

            if (id is null) return BadRequest("Invalid id");
            var employee = _employeeRepository.Get(id.Value);
            if (employee is null) return NotFound(new {StatusCode=400,message=$"Employee with id : {id} is not Found " }   );
            var employeeDto = new CreateEmployeeDto()
            {
              
                Name = employee.Name,
                Address = employee.Address,
                Age = employee.Age,
                CreatAt = employee.CreatAt,
                HiringDate = employee.HiringDate,
                Email = employee.Email,
                IsActive = employee.IsActive,
                IsDeleted = employee.IsDeleted,
                Phone = employee.Phone,
                Salary = employee.Salary
            };
            return View(employeeDto);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([FromRoute] int id, CreateEmployeeDto model)
        { 


            if (ModelState.IsValid)
            {
                //if (id != model.Id) return BadRequest("");
                var employee = new Employee()
                {
                    Id=id ,
                    Name = model.Name,
                    Address = model.Address,
                    Age = model.Age,
                    CreatAt = model.CreatAt,
                    HiringDate = model.HiringDate,
                    Email = model.Email,
                    IsActive = model.IsActive,
                    IsDeleted = model.IsDeleted,
                    Phone = model.Phone,
                    Salary = model.Salary
                };
                var count = _employeeRepository.Update(employee);
                if (count > 0)
                { return RedirectToAction(nameof(Index)); }


            }
            return View(model);
        }

      
        [HttpGet]
        public IActionResult Delete(int? id)
        {

            if (id is null) return BadRequest("Invalid ID  : ");
            var empolyees = _employeeRepository.Get(id.Value);
            if (empolyees is null) return NotFound(new { StatusCode = 404, message = $"Department With id {id} is not valid " });
            return View(empolyees);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete([FromRoute] int id, Employee empolyees)
        {



            if (ModelState.IsValid)
            {
                if (id != empolyees.Id) return BadRequest("Invalid ID  :");

                var count = _employeeRepository.Delete(empolyees);
                if (count > 0)
                { return RedirectToAction(nameof(Index)); }


            }
            return View(empolyees);
        }
    }
}

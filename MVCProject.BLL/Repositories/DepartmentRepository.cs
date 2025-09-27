using MVCProject.BLL.Interfaces;
using MVCProject.DAL.Data.Contexts;
using MVCProject.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVCProject.BLL.Repositories
{
    public class DepartmentRepository : GenericRepository<Department>, IDepartmentRepository
    {
        #region MyRegion
        //private readonly CompanyDbContext _context; //Null
        //public DepartmentRepository(CompanyDbContext context)
        //{

        //    _context = context;
        //}
        //public IEnumerable<Department> GetAll()
        //{

        //    return _context.Departments.ToList();


        //}
        //public Department? Get(int id)
        //{

        //    return _context.Departments.Find(id);
        //}
        //public int Add(Department model)
        //{

        //    _context.Add(model);
        //    return _context.SaveChanges();
        //}
        //public int Update(Department model)
        //{

        //    _context.Update(model);
        //    return _context.SaveChanges();
        //}

        //public int Delete(Department model)
        //{
        //    _context.Departments.Remove(model);
        //    return _context.SaveChanges();
        //} 
        #endregion


        public DepartmentRepository(CompanyDbContext context) : base(context)
        {
        }

            



        }
    }

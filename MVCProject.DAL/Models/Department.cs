using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVCProject.DAL.Models
{
    public class Department:BaseEntity
    {
        //public int Id { get; set; }  
        public int Code { get; set; }
        //public string Name { get; set; }
        public DateTime CreateAt { get; set; }

        
        public List<Employee> Employees { get; set; }

    }
}

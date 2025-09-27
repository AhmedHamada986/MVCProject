using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MVCProject.PL.Dtos
{
    public class CreateEmployeeDto
    {
        [Required(ErrorMessage ="Employee Name is Required !")]
        public string Name { get; set; }
        [Range(22,60,ErrorMessage ="Age is not valid ")]
        public int? Age { get; set; }
        [DataType(DataType.EmailAddress ,ErrorMessage ="Email is not valid !")]
        public string Email { get; set; }
        //[RegularExpression(@"[0-9]{1,3}-[a-zA-z] {5,10}-[a-zA-z]{4,10}-[a-zA-z]{5,10}$",ErrorMessage ="Address Not Valid")]
        public string Address { get; set; }
        [Phone]
        public string Phone { get; set; }
        [DataType(DataType.Currency)]
        public decimal Salary { get; set; }

        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        [DisplayName("Hiring Date")]
        public DateTime HiringDate { get; set; }
        [DisplayName("Create At")]

        public DateTime CreatAt { get; set; }
    }
}

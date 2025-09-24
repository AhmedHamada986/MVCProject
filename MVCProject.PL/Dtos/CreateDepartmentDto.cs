using System.ComponentModel.DataAnnotations;

namespace MVCProject.PL.Dtos
{
    public class CreateDepartmentDto
    {
        [Required(ErrorMessage ="Code is Required !")]
        public int Code { get; set; }
        [Required(ErrorMessage = "Name is Required !")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Creat At is Required !")]
        public DateTime CreateAt { get; set; }
    }
}

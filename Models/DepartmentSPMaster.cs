
using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class DepartmentADOMaster
    {
        [Key]
        public int DepartmentId { get; set; }

        [Required(ErrorMessage = "Please enter department name")]
        public string DepartmentName { get; set; }
    }
}


using System.ComponentModel.DataAnnotations;
namespace WebApplication2.Models
{
    public class DesignationADOMaster
    {
        [Key]
        public int DesignationId { get; set; }

        [Required(ErrorMessage = "Please enter designation")]
        public string DesignationName { get; set; }
        
    }
}

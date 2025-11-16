using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication2.Models
{
    public class EmployeeEFMaster
    {
        [Key]
        public int EmpId { get; set; }

        [Required(ErrorMessage = "Employee first name is required")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "First name must be between 3 & 20 characters.")]
        [Display(Name = "First Name")]
        public string EmpFirstName { get; set; }

        [Required(ErrorMessage = "Employee middle name is required")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Middle name must be between 3 & 20 characters.")]
        [Display(Name = "Middle Name")]
        public string EmpMiddleName { get; set; }

        [Required(ErrorMessage = "Employee last name is required")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Last name must be between 3 & 20 characters.")]
        [Display(Name = "Last Name")]
        public string EmpLastName { get; set; }

        [Required(ErrorMessage = "Please enter employee email ID")]
        [Display(Name = "Email ID")]
        public string EmailId { get; set; }

        [Required(ErrorMessage = "Please select birth date")]
        [Display(Name = "Birth Date")]
        public DateTime? BirthDate { get; set; }

        [Required, StringLength(15)]
        [Display(Name = "Gender")]
        public string EmpGender { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [StringLength(13, MinimumLength = 10, ErrorMessage = "Please enter valid 10 digit phone number.")]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Employee address is required.")]
        [Display(Name = "Resident Address")]
        public string EmployeeAddress { get; set; }

        [Required(ErrorMessage = "Please enter employee salary")]
        [Range(0, int.MaxValue)]
        [Display(Name = "Salary")]
        public decimal Salary { get; set; }

        [Required(ErrorMessage = "Please select employee status")]
        [Display(Name = "Status")]
        public bool EmpStatus { get; set; }

        [ForeignKey(nameof(DepartmentEFMaster))]
        [Required(ErrorMessage = "Please Select Department")]
        [Display(Name = "Department")]
        public int DepartmentId { get; set; }
        public DepartmentEFMaster? DepartmentEFMaster { get; set; }

        [ForeignKey(nameof(DesignationEFMaster))]
        [Required(ErrorMessage = "Please Select Designation")]
        [Display(Name = "Designation")]
        public int DesignationId { get; set; }
        public DesignationEFMaster? DesignationEFMaster { get; set; }
    }
}

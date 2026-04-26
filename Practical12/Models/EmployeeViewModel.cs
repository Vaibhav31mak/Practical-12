using System;
using System.ComponentModel.DataAnnotations;

namespace Practical12.Models
{
    public class EmployeeViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "First Name is required")]
        [StringLength(100)]
        public string FirstName { get; set; }
        [StringLength(100)]
        public string MiddleName { get; set; }
        [Required(ErrorMessage = "Last Name is required")]
        [StringLength(100)]
        public string LastName { get; set; }
        [Required(ErrorMessage = "Date of Birth is required")]
        [DataType(DataType.Date)]
        public DateTime DOB { get; set; }

        // This is MaxLength(10) to validate the mobile number of 10 digits.
        // Ideally mobile numbers can have different formats and lengths based on country.
        // But to persist the practical requirement, I have kept it VARCHAR(10).
        [Required]
        [MaxLength(10)]
        public string MobileNumber { get; set; }
        [StringLength(100)]
        public string Address { get; set; }
        [Range(0, 9999999)]
        public decimal Salary { get; set; }
        public int? DesignationId { get; set; }
    }
}
using BLL.Validations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BLL.DTOs
{
    public class DoctorDTO
    {
        public int Id { get; set; }

        [Required]
        [RegularExpression(@"^Dr\.\s.+$", ErrorMessage = "Doctor name must start with 'Dr.'")]
        [StringLength(50)]
        public string Name { get; set; } = null!;

        [Required]
        [StringLength(50)]
        public string Specialization { get; set; } = null!;

        [Required]
        [RegularExpression(@"^\d{11}$", ErrorMessage = "Phone number must be 11 digits")]
        [StringLength(50)]
        public string Phone { get; set; } = null!;

        [Required]
        [EmailAddress]
        [StringLength(50)]
        [UniqueEmail(ErrorMessage = "Email already exists")]
        public string Email { get; set; } = null!;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;

        [Required]
        [StringLength(50)]
        public string AvailableDays { get; set; } = null!;

        [Required]
        public decimal ConsultationFee { get; set; }
    }
}

using BLL.Validations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BLL.DTOs
{
        public class PatientDTO
        {
            public int Id { get; set; }

            [Required]
            [StringLength(50)]
            public string Name { get; set; } = null!;

            [Required]
            [Range(1, 100)]
            public int Age { get; set; }

            [Required]
            [StringLength(50)]
            public string Gender { get; set; } = null!;

            [Required]
            [StringLength(50)]
            public string Phone { get; set; } = null!;

            [Required]
            [StringLength(50)]
            public string Address { get; set; } = null!;

            [StringLength(50)]
            public string? BloodGroup { get; set; }

            [Required]
            [EmailAddress]
            [StringLength(50)]
            [UniqueEmail(ErrorMessage = "Email already exists")]
        public string Email { get; set; } = null!;

            [Required]
            [DataType(DataType.Password)]
            public string Password { get; set; } = null!;
        }
    }

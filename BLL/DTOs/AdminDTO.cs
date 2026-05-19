using BLL.Validations;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.DTOs
{
    public class AdminDTO
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        
        [UniqueEmail(ErrorMessage = "Email already exists")]
        public string Email { get; set; } = null!;

        public string Password { get; set; } = null!;
    }
}

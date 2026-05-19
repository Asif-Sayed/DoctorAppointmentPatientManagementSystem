        using System;
        using System.Collections.Generic;
        using System.ComponentModel.DataAnnotations;
        using System.Text;

namespace BLL.DTOs
{
    public class PrescriptionDTO
    {
        public int Id { get; set; }

        [Required]
        public int AppointmentId { get; set; }

        [Required]
        [StringLength(50)]
        public string MedicineDetails { get; set; } = null!;

        [StringLength(50)]
        public string? Advice { get; set; }
    }
}


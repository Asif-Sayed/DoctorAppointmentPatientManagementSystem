using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.DTOs
{
    public class ReportDTO
    {
        public int AppointmentId { get; set; }

        public string? DoctorName { get; set; }

        public string? PatientName { get; set; }

        public DateTime AppointmentDate { get; set; }

        public string? Status { get; set; }

        public string? ProblemDescription { get; set; }
    }
}
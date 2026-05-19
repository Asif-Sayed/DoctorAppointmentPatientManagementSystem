using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.DTOs
{
    public class DashboardReportDTO
    {
        public int TotalDoctors { get; set; }

        public int TotalPatients { get; set; }

        public int TotalAppointments { get; set; }

        public int TotalPrescriptions { get; set; }

        public int PendingAppointments { get; set; }

        public int ApprovedAppointments { get; set; }

        public int CancelledAppointments { get; set; }
    }
}

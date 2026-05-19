using BLL.DTOs;
using DAL.EF;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services
{
    public class ReportService
    {
        private readonly DoctorAppointmentDbContext db;

        public ReportService(DoctorAppointmentDbContext db)
        {
            this.db = db;
        }

        public DashboardReportDTO DashboardSummary()
        {
            var data = new DashboardReportDTO
            {
                TotalDoctors = db.Doctors.Count(),
                TotalPatients = db.Patients.Count(),
                TotalAppointments = db.Appointments.Count(),
                TotalPrescriptions = db.Prescriptions.Count(),

                PendingAppointments = db.Appointments.Count(a => a.Status == "Pending"),
                ApprovedAppointments = db.Appointments.Count(a => a.Status == "Approved"),
                CancelledAppointments = db.Appointments.Count(a => a.Status == "Cancelled")
            };

            return data;
        }

       

        public List<ReportDTO> DoctorAppointments(int doctorId)
        {
            var data = db.Appointments
                .Include(a => a.Doctor)
                .Include(a => a.Patient)
                .Where(a => a.DoctorId == doctorId)
                .Select(a => new ReportDTO
                {
                    AppointmentId = a.Id,
                    DoctorName = a.Doctor.Name,
                    PatientName = a.Patient.Name,
                    AppointmentDate = a.AppointmentDate,
                    Status = a.Status,
                    ProblemDescription = a.ProblemDescription
                })
                .ToList();

            return data;
        }

        public List<ReportDTO> PatientHistory(int patientId)
        {
            var data = db.Appointments
                .Include(a => a.Doctor)
                .Include(a => a.Patient)
                .Where(a => a.PatientId == patientId)
                .Select(a => new ReportDTO
                {
                    AppointmentId = a.Id,
                    DoctorName = a.Doctor.Name,
                    PatientName = a.Patient.Name,
                    AppointmentDate = a.AppointmentDate,
                    Status = a.Status,
                    ProblemDescription = a.ProblemDescription
                })
                .ToList();

            return data;
        }
    }
}


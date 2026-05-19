using BLL.Services;
using DoctorAppointmentPatientManagementSystem.AuthFilter;
using Microsoft.AspNetCore.Mvc;
using System;

namespace DoctorAppointmentPatientManagementSystem.Controllers
{
    [Admin]
    public class ReportController : Controller
    {
        ReportService reportService;
        DoctorService doctorService;
        PatientService patientService;

        public ReportController(
            ReportService reportService,
            DoctorService doctorService,
            PatientService patientService)
        {
            this.reportService = reportService;
            this.doctorService = doctorService;
            this.patientService = patientService;
        }

        public IActionResult Index()
        {
            var data = reportService.DashboardSummary();
            return View(data);
        }

        

        [HttpGet]
        public IActionResult DoctorAppointments()
        {
            ViewBag.Doctors = doctorService.Get();

            return View();
        }

        [HttpPost]
        public IActionResult DoctorAppointments(int doctorId)
        {
            ViewBag.Doctors = doctorService.Get();

            var data = reportService.DoctorAppointments(doctorId);
            return View(data);
        }

        [HttpGet]
        public IActionResult PatientHistory()
        {
            ViewBag.Patients = patientService.Get();

            return View();
        }

        [HttpPost]
        public IActionResult PatientHistory(int patientId)
        {
            ViewBag.Patients = patientService.Get();

            var data = reportService.PatientHistory(patientId);
            return View(data);
        }
    }
}
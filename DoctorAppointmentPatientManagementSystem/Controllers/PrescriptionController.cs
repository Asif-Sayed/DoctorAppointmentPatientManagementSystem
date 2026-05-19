using BLL.DTOs;
using DoctorAppointmentPatientManagementSystem.AuthFilter;
using BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace DoctorAppointmentPatientManagementSystem.Controllers
{
    [Logged]
    public class PrescriptionController : Controller
    {
        PrescriptionService prescriptionService;
        AppointmentService appointmentService;

        public PrescriptionController(
            PrescriptionService prescriptionService,
            AppointmentService appointmentService)
        {
            this.prescriptionService = prescriptionService;
            this.appointmentService = appointmentService;
        }

        private bool IsLoggedIn()
        {
            return HttpContext.Session.GetString("Email") != null;
        }

        private string? GetRole()
        {
            return HttpContext.Session.GetString("Role");
        }

        private int GetUserId()
        {
            var userId = HttpContext.Session.GetString("UserId");

            if (userId == null)
            {
                return 0;
            }

            return int.Parse(userId);
        }

        public IActionResult Index()
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction("Login", "Auth");
            }

            var role = GetRole();

            if (role == "Doctor")
            {
                var doctorId = GetUserId();
                var data = prescriptionService.GetByDoctorId(doctorId);
                return View(data);
            }

            if (role == "Patient")
            {
                var patientId = GetUserId();
                var data = prescriptionService.GetByPatientId(patientId);
                return View(data);
            }

            var allData = prescriptionService.Get();
            return View(allData);
        }

        [Doctor]
        [HttpGet]
        public IActionResult Create()
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction("Login", "Auth");
            }

            var role = GetRole();

            if (role != "Doctor")
            {
                return RedirectToAction("Index");
            }

            var doctorId = GetUserId();

            var appointments = appointmentService.GetByDoctorId(doctorId)
                                .Where(a => a.Status == "Approved")
                                .ToList();

            ViewBag.Appointments = appointments;

            return View(new PrescriptionDTO());
        }

        [Doctor]
        [HttpPost]
        public IActionResult Create(PrescriptionDTO p)
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction("Login", "Auth");
            }

            var role = GetRole();

            if (role != "Doctor")
            {
                return RedirectToAction("Index");
            }

            var doctorId = GetUserId();

            var appointment = appointmentService.Get(p.AppointmentId);

            if (appointment == null)
            {
                TempData["Msg"] = "Appointment not found.";
                TempData["Class"] = "alert-danger";

                ViewBag.Appointments = appointmentService.GetByDoctorId(doctorId)
                                       .Where(a => a.Status == "Approved")
                                       .ToList();

                return View(p);
            }

            if (appointment.DoctorId != doctorId)
            {
                TempData["Msg"] = "You can create prescription only for your own appointment.";
                TempData["Class"] = "alert-danger";

                ViewBag.Appointments = appointmentService.GetByDoctorId(doctorId)
                                       .Where(a => a.Status == "Approved")
                                       .ToList();

                return View(p);
            }

            if (appointment.Status != "Approved")
            {
                TempData["Msg"] = "You can create prescription only for approved appointment.";
                TempData["Class"] = "alert-danger";

                ViewBag.Appointments = appointmentService.GetByDoctorId(doctorId)
                                       .Where(a => a.Status == "Approved")
                                       .ToList();

                return View(p);
            }

            if (ModelState.IsValid)
            {
                var res = prescriptionService.Create(p);

                if (res)
                {
                    return RedirectToAction("Index");
                }

                TempData["Msg"] = "Prescription already exists for this appointment.";
                TempData["Class"] = "alert-danger";
            }

            ViewBag.Appointments = appointmentService.GetByDoctorId(doctorId)
                                   .Where(a => a.Status == "Approved")
                                   .ToList();

            return View(p);
        }

        [Doctor]
        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction("Login", "Auth");
            }

            var role = GetRole();

            if (role != "Doctor")
            {
                return RedirectToAction("Index");
            }

            var data = prescriptionService.Get(id);

            if (data == null)
            {
                return RedirectToAction("Index");
            }

            var doctorId = GetUserId();
            var appointment = appointmentService.Get(data.AppointmentId);

            if (appointment == null || appointment.DoctorId != doctorId)
            {
                return RedirectToAction("Index");
            }

            ViewBag.Appointments = appointmentService.GetByDoctorId(doctorId)
                                   .Where(a => a.Status == "Approved")
                                   .ToList();

            return View(data);
        }
        [Doctor]
        [HttpPost]
        public IActionResult Edit(PrescriptionDTO p)
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction("Login", "Auth");
            }

            var role = GetRole();

            if (role != "Doctor")
            {
                return RedirectToAction("Index");
            }

            var doctorId = GetUserId();
            var appointment = appointmentService.Get(p.AppointmentId);

            if (appointment == null || appointment.DoctorId != doctorId)
            {
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {
                var res = prescriptionService.Update(p);

                if (res)
                {
                    return RedirectToAction("Index");
                }
            }

            ViewBag.Appointments = appointmentService.GetByDoctorId(doctorId)
                                   .Where(a => a.Status == "Approved")
                                   .ToList();

            return View(p);
        }

        
        [HttpGet]
        public IActionResult Details(int id)
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction("Login", "Auth");
            }

            var data = prescriptionService.Get(id);

            if (data == null)
            {
                return RedirectToAction("Index");
            }

            var role = GetRole();
            var userId = GetUserId();
            var appointment = appointmentService.Get(data.AppointmentId);

            if (appointment == null)
            {
                return RedirectToAction("Index");
            }

            if (role == "Doctor" && appointment.DoctorId != userId)
            {
                return RedirectToAction("Index");
            }

            if (role == "Patient" && appointment.PatientId != userId)
            {
                return RedirectToAction("Index");
            }

            return View(data);
        }
    }
}
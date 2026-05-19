using BLL.DTOs;
using DoctorAppointmentPatientManagementSystem.AuthFilter;
using BLL.Services;
using Microsoft.AspNetCore.Mvc;


namespace DoctorAppointmentPatientManagementSystem.Controllers
{
    [Logged]
    public class AppointmentController : Controller
    {
        AppointmentService appointmentService;
        DoctorService doctorService;
        PatientService patientService;

        public AppointmentController(
            AppointmentService service,
            DoctorService doctorService,
            PatientService patientService)
        {
            this.appointmentService = service;
            this.doctorService = doctorService;
            this.patientService = patientService;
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

            if (role == "Patient")
            {
                var patientId = GetUserId();
                var patientData = appointmentService.GetByPatientId(patientId);
                return View(patientData);
            }

            if (role == "Doctor")
            {
                var doctorId = GetUserId();
                var doctorData = appointmentService.GetByDoctorId(doctorId);
                return View(doctorData);
            }

            var data = appointmentService.Get();
            return View(data);
        }


        [Patient]
        [HttpGet]
        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("Email") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            ViewBag.Doctors = doctorService.Get();
            ViewBag.Specializations = doctorService.GetSpecializations();

            var role = HttpContext.Session.GetString("Role");

            if (role != "Patient")
            {
                ViewBag.Patients = patientService.Get();
            }

            return View(new AppointmentDTO());
        }

        [Patient]
        [HttpPost]
        public IActionResult Create(AppointmentDTO a)
        {
            if (HttpContext.Session.GetString("Email") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var role = HttpContext.Session.GetString("Role");

            if (role == "Patient")
            {
                var userId = HttpContext.Session.GetString("UserId");

                if (userId != null)
                {
                    a.PatientId = int.Parse(userId);
                }
            }

            if (string.IsNullOrEmpty(a.Status))
            {
                a.Status = "Pending";
            }

            if (ModelState.IsValid)
            {
                var res = appointmentService.Create(a);

                if (res)
                {
                    return RedirectToAction("Index");
                }

                TempData["Msg"] = "Doctor is not available or already booked on this date.";
                TempData["Class"] = "alert-danger";
            }

            ViewBag.Doctors = doctorService.Get();
            ViewBag.Specializations = doctorService.GetSpecializations();

            if (role != "Patient")
            {
                ViewBag.Patients = patientService.Get();
            }

            return View(a);
        }

        [Admin]
        [Doctor]
        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction("Login", "Auth");
            }

            var role = GetRole();

            if (role == "Patient")
            {
                return RedirectToAction("Index");
            }

            var data = appointmentService.Get(id);

            ViewBag.Doctors = doctorService.Get();
            ViewBag.Patients = patientService.Get();

            return View(data);
        }

        [Admin]
        [Doctor]
        [HttpPost]
        public IActionResult Edit(AppointmentDTO a)
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction("Login", "Auth");
            }

            var role = GetRole();

            if (role == "Patient")
            {
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {
                var res = appointmentService.Update(a);

                if (res)
                {
                    return RedirectToAction("Index");
                }
            }

            ViewBag.Doctors = doctorService.Get();
            ViewBag.Patients = patientService.Get();

            return View(a);
        }

        
        [HttpGet]
        public IActionResult Details(int id)
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction("Login", "Auth");
            }

            var data = appointmentService.Get(id);
            return View(data);
        }

        [Admin]
        [Doctor]
        [HttpGet]
        public IActionResult Delete(int id)
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction("Login", "Auth");
            }

            var role = GetRole();

            if (role == "Patient")
            {
                return RedirectToAction("Index");
            }

            var data = appointmentService.Get(id);
            return View(data);
        }

        [Admin]
        [Doctor]
        [HttpPost]
        public IActionResult Delete(int id, string Decision)
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction("Login", "Auth");
            }

            var role = GetRole();

            if (role == "Patient")
            {
                return RedirectToAction("Index");
            }

            if (Decision.Equals("Yes"))
            {
                appointmentService.Delete(id);
                return RedirectToAction("Index");
            }

            return RedirectToAction("Index");
        }

        public IActionResult ChangeStatus(int id, string status)
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction("Login", "Auth");
            }

            var role = GetRole();

            if (role == "Patient")
            {
                return RedirectToAction("Index");
            }

            appointmentService.ChangeStatus(id, status);
            return RedirectToAction("Index");
        }

        public IActionResult ByDoctor(int doctorId)
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction("Login", "Auth");
            }

            var data = appointmentService.GetByDoctorId(doctorId);
            return View("Index", data);
        }

        public IActionResult ByPatient(int patientId)
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction("Login", "Auth");
            }

            var data = appointmentService.GetByPatientId(patientId);
            return View("Index", data);
        }

        public IActionResult ByStatus(string status)
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction("Login", "Auth");
            }

            var data = appointmentService.GetByStatus(status);
            return View("Index", data);
        }
    }
}
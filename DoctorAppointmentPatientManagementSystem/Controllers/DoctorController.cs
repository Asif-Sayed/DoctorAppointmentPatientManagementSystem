
using BLL.DTOs;
using BLL.Services;
using DoctorAppointmentPatientManagementSystem.AuthFilter;
using Microsoft.AspNetCore.Mvc;

namespace DoctorAppointmentPatientManagementSystem.Controllers
{
    [Doctor]
    public class DoctorController : Controller
    {
        DoctorService doctorService;

        public DoctorController(DoctorService doctorService)
        {
            this.doctorService = doctorService;
        }

        
        public IActionResult Index(string specialization)
        {
            var role = HttpContext.Session.GetString("Role");

            ViewBag.Specializations = doctorService.GetSpecializations();
            ViewBag.SelectedSpecialization = specialization;

            var data = string.IsNullOrEmpty(specialization)
                ? doctorService.Get()
                : doctorService.SearchBySpecialization(specialization);

            if (role == "Admin")
            {
                return View("AdminIndex", data);
            }

            if (role == "Doctor")
            {
                return View("Index", data);
            }

            return RedirectToAction("Login", "Auth");
        }

        [Admin]
        [HttpGet]
        public IActionResult Create()
        {
            return View(new DoctorDTO());
        }

        [Admin]
        [HttpPost]
        public IActionResult Create(DoctorDTO d)
        {
            if (ModelState.IsValid)
            {
                var res = doctorService.Create(d);

                if (res)
                {
                    return RedirectToAction("Index");
                }
            }

            return View(d);
        }

        [Admin]
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var data = doctorService.Get(id);
            return View(data);
        }

        [Admin]
        [HttpPost]
        public IActionResult Edit(DoctorDTO d)
        {
            if (ModelState.IsValid)
            {
                var res = doctorService.Update(d);

                if (res)
                {
                    return RedirectToAction("Index");
                }
            }

            return View(d);
        }

        
        [HttpGet]
        public IActionResult Details(int id)
        {
            var data = doctorService.Get(id);
            return View(data);
        }

        [Admin]
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var data = doctorService.Get(id);
            return View(data);
        }

        [Admin]
        [HttpPost]
        public IActionResult Delete(int id, string Decision)
        {
            if (Decision.Equals("Yes"))
            {
                doctorService.Delete(id);
            }

            return RedirectToAction("Index");
        }
    }
}
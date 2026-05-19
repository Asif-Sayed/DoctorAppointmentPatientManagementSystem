using BLL.DTOs;
using BLL.Services;
using DoctorAppointmentPatientManagementSystem.AuthFilter;
using Microsoft.AspNetCore.Mvc;

namespace DoctorAppointmentPatientManagementSystem.Controllers
{
    [Patient]
    public class PatientController : Controller
    {
        PatientService patientService;

        public PatientController(PatientService service)
        {
            this.patientService = service;
        }

        
        public IActionResult Index()
        {
            var data = patientService.Get();
            return View(data);
        }


        
        [HttpGet]
        public IActionResult Create()
        {
            return View(new PatientDTO());
        }
        
        [HttpPost]
        public IActionResult Create(PatientDTO p)
        {
            if (ModelState.IsValid)
            {
                var res = patientService.Create(p);

                if (res)
                {
                    return RedirectToAction("Index");
                }
            }

            return View(p);
        }

        
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var data = patientService.Get(id);
            return View(data);
        }

       
        [HttpPost]
        public IActionResult Edit(PatientDTO p)
        {
            if (ModelState.IsValid)
            {
                var res = patientService.Update(p);

                if (res)
                {
                    return RedirectToAction("Index");
                }
            }

            return View(p);
        }

        
        [HttpGet]
        public IActionResult Details(int id)
        {
            var data = patientService.Get(id);
            return View(data);
        }

        
        
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var data = patientService.Get(id);
            return View(data);
        }

        
        
        [HttpPost]
        public IActionResult Delete(int id, string Decision)
        {
            if (Decision.Equals("Yes"))
            {
                patientService.Delete(id);
            }

            return RedirectToAction("Index");
        }

        [Admin]
        [HttpGet]
        public IActionResult AdminDelete(int id)
        {
            var data = patientService.Get(id);
            return View(data);
        }

        [Admin]
        [HttpPost]
        public IActionResult AdminDelete(int id, string Decision)
        {
            if (Decision.Equals("Yes"))
            {
                patientService.Delete(id);
                return RedirectToAction("Index");
            }

            return RedirectToAction("Index");
        }

    }
}
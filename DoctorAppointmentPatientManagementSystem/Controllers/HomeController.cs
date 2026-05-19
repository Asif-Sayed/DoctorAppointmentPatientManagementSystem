using DoctorAppointmentPatientManagementSystem.AuthFilter;
using DoctorAppointmentPatientManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using static DoctorAppointmentPatientManagementSystem.AuthFilter.Logged;

namespace DoctorAppointmentPatientManagementSystem.Controllers
{
    [Logged]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

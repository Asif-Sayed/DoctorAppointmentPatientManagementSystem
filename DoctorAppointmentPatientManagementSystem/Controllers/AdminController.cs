using BLL.Services;
using DoctorAppointmentPatientManagementSystem.AuthFilter;
using Microsoft.AspNetCore.Mvc;

namespace DoctorAppointmentPatientManagementSystem.Controllers
{
    [Admin]

    public class AdminController : Controller
    {
        AdminService adminService;
        public AdminController(AdminService adminService)
        {
            this.adminService = adminService;
        }

        
        public IActionResult Index()
        {
            ViewBag.UserName = HttpContext.Session.GetString("");
            return View();
        }
    }
}

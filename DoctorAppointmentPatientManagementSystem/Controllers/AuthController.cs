using BLL.DTOs;
using BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace DoctorAppointmentPatientManagementSystem.Controllers
{

    public class AuthController : Controller
    {
        AuthService authService;

        public AuthController(AuthService authService)
        {
            this.authService = authService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginDTO());
        }

        [HttpPost]
        public IActionResult Login(LoginDTO login)
        {
            if (ModelState.IsValid)
            {
                var role = authService.Login(login);

                if (role != "")
                {
                    var userId = authService.GetUserId(login.Email, role);
                    var name = authService.GetUserName(login.Email, role);

                    HttpContext.Session.SetString("Email", login.Email);
                    HttpContext.Session.SetString("Name", name);
                    HttpContext.Session.SetString("Role", role);
                    HttpContext.Session.SetString("UserId", userId.ToString());

                    if (role == "Admin")
                    {
                        return RedirectToAction("Index", "Admin");
                    }
                    else if (role == "Doctor")
                    {
                        return RedirectToAction("Index", "Doctor");
                    }
                    else if (role == "Patient")
                    {
                        return RedirectToAction("Index", "Patient");
                    }
                }

                TempData["Msg"] = "Invalid email or password";
                TempData["Class"] = "alert-danger";
            }

            return View(login);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DoctorAppointmentPatientManagementSystem.AuthFilter
{
    public class Admin : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var email = context.HttpContext.Session.GetString("Email");
            var role = context.HttpContext.Session.GetString("Role");

            if (string.IsNullOrEmpty(email) || role != "Admin")
            {
                context.Result = new RedirectToActionResult("Login", "Auth", null);
            }
        }
    }
}
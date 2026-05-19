using BLL.DTOs;
using BLL.Helpers;
using DAL.Repos;

namespace BLL.Services
{
    public class AuthService
    {
        AuthRepo repo;

        public AuthService(AuthRepo repo)
        {
            this.repo = repo;
        }

        public string Login(LoginDTO login)
        {
            var admin = repo.GetAdminByEmail(login.Email);

            if (admin != null && PasswordHelper.VerifyPassword(login.Password, admin.Password))
            {
                return "Admin";
            }

            var doctor = repo.GetDoctorByEmail(login.Email);

            if (doctor != null && PasswordHelper.VerifyPassword(login.Password, doctor.Password))
            {
                return "Doctor";
            }

            var patient = repo.GetPatientByEmail(login.Email);

            if (patient != null && PasswordHelper.VerifyPassword(login.Password, patient.Password))
            {
                return "Patient";
            }

            return "";
        }

        public int GetUserId(string email, string role)
        {
            if (role == "Admin")
            {
                var admin = repo.GetAdminByEmail(email);

                if (admin != null)
                {
                    return admin.Id;
                }
            }

            else if (role == "Doctor")
            {
                var doctor = repo.GetDoctorByEmail(email);

                if (doctor != null)
                {
                    return doctor.Id;
                }
            }

            else if (role == "Patient")
            {
                var patient = repo.GetPatientByEmail(email);

                if (patient != null)
                {
                    return patient.Id;
                }
            }

            return 0;
        }

        public string GetUserName(string email, string role)
        {
            if (role == "Admin")
            {
                var admin = repo.GetAdminByEmail(email);

                if (admin != null)
                {
                    return admin.Name;
                }
            }

            else if (role == "Doctor")
            {
                var doctor = repo.GetDoctorByEmail(email);

                if (doctor != null)
                {
                    return doctor.Name;
                }
            }

            else if (role == "Patient")
            {
                var patient = repo.GetPatientByEmail(email);

                if (patient != null)
                {
                    return patient.Name;
                }
            }

            return "";
        }
    }
}
using DAL.EF;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace BLL.Validations
{
    public class UniqueEmailAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
            {
                return ValidationResult.Success;
            }

            var email = value.ToString();

            if (string.IsNullOrEmpty(email))
            {
                return ValidationResult.Success;
            }

            var db = (DoctorAppointmentDbContext?)validationContext.GetService(typeof(DoctorAppointmentDbContext));

            if (db == null)
            {
                return ValidationResult.Success;
            }

            var idProperty = validationContext.ObjectType.GetProperty("Id");
            int currentId = 0;

            if (idProperty != null)
            {
                var idValue = idProperty.GetValue(validationContext.ObjectInstance);

                if (idValue != null)
                {
                    currentId = (int)idValue;
                }
            }

            var dtoName = validationContext.ObjectType.Name;

            bool exists = false;

            if (dtoName == "AdminDTO")
            {
                exists = db.Admins.Any(a => a.Email == email && a.Id != currentId)
                      || db.Doctors.Any(d => d.Email == email)
                      || db.Patients.Any(p => p.Email == email);
            }
            else if (dtoName == "DoctorDTO")
            {
                exists = db.Doctors.Any(d => d.Email == email && d.Id != currentId)
                      || db.Admins.Any(a => a.Email == email)
                      || db.Patients.Any(p => p.Email == email);
            }
            else if (dtoName == "PatientDTO")
            {
                exists = db.Patients.Any(p => p.Email == email && p.Id != currentId)
                      || db.Admins.Any(a => a.Email == email)
                      || db.Doctors.Any(d => d.Email == email);
            }

            if (exists)
            {
                return new ValidationResult(ErrorMessage ?? "Email already exists");
            }

            return ValidationResult.Success;
        }
    }
}
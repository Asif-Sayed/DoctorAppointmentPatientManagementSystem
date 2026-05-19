using DAL.EF;
using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repos
{
    public class AuthRepo
    {
        DoctorAppointmentDbContext db;

        public AuthRepo(DoctorAppointmentDbContext db)
        {
            this.db = db;
        }

        public Admin GetAdminByEmail(string email)
        {
            return db.Admins.FirstOrDefault(a => a.Email == email);
        }

        public Doctor GetDoctorByEmail(string email)
        {
            return db.Doctors.FirstOrDefault(d => d.Email == email);
        }

        public Patient GetPatientByEmail(string email)
        {
            return db.Patients.FirstOrDefault(p => p.Email == email);
        }
    }
}

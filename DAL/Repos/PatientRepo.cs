using DAL.EF;
using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace DAL.Repos
{
    public class PatientRepo
    {
        DoctorAppointmentDbContext db;

        public PatientRepo(DoctorAppointmentDbContext db)
        {
            this.db = db;
        }

        public bool Create(Patient p)
        {
            db.Patients.Add(p);
            return db.SaveChanges() > 0;
        }

        public List<Patient> Get()
        {
            return db.Patients.ToList();
        }

        public Patient Get(int id)
        {
            return db.Patients.Find(id);
        }

        public bool Update(Patient p)
        {
            var exobj = db.Patients.Find(p.Id);

            if (exobj == null)
            {
                return false;
            }

            db.Entry(exobj).CurrentValues.SetValues(p);
            return db.SaveChanges() > 0;
        }

        public bool Delete(int id)
        {
            var exobj = db.Patients.Find(id);

            if (exobj == null)
            {
                return false;
            }

            db.Patients.Remove(exobj);
            return db.SaveChanges() > 0;
        }

        public int Count()
        {
            return db.Patients.Count();
        }
    }
}

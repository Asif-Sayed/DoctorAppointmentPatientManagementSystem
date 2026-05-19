using DAL.EF;
using DAL.EF.Tables;
using System.Collections.Generic;
using System.Linq;

namespace DAL.Repos
{
    public class DoctorRepo
    {
        DoctorAppointmentDbContext db;

        public DoctorRepo(DoctorAppointmentDbContext db)
        {
            this.db = db;
        }

        public bool Create(Doctor d)
        {
            db.Doctors.Add(d);
            return db.SaveChanges() > 0;
        }

        public List<Doctor> Get()
        {
            return db.Doctors.ToList();
        }

        public Doctor Get(int id)
        {
            return db.Doctors.Find(id);
        }

        public bool Update(Doctor d)
        {
            var exobj = db.Doctors.Find(d.Id);

            if (exobj == null)
            {
                return false;
            }

            db.Entry(exobj).CurrentValues.SetValues(d);
            return db.SaveChanges() > 0;
        }

        public bool Delete(int id)
        {
            var exobj = db.Doctors.Find(id);

            if (exobj == null)
            {
                return false;
            }

            db.Doctors.Remove(exobj);
            return db.SaveChanges() > 0;
        }

        public List<Doctor> SearchByName(string name)
        {
            return db.Doctors
                     .Where(d => d.Name.Contains(name))
                     .ToList();
        }

        public List<Doctor> SearchBySpecialization(string specialization)
        {
            return db.Doctors
                     .Where(d => d.Specialization == specialization)
                     .ToList();
        }

        public List<string> GetSpecializations()
        {
            return db.Doctors
                     .Where(d => d.Specialization != null && d.Specialization != "")
                     .Select(d => d.Specialization)
                     .Distinct()
                     .ToList();
        }

        public int Count()
        {
            return db.Doctors.Count();
        }
    }
}
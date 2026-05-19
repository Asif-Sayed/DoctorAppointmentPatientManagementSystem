using DAL.EF;
using DAL.EF.Tables;
using System.Collections.Generic;
using System.Linq;

namespace DAL.Repos
{
    public class AdminRepo
    {
        DoctorAppointmentDbContext db;

        public AdminRepo(DoctorAppointmentDbContext db)
        {
            this.db = db;
        }

        public bool Create(Admin a)
        {
            db.Admins.Add(a);
            return db.SaveChanges() > 0;
        }

        public List<Admin> Get()
        {
            return db.Admins.ToList();
        }

        public Admin Get(int id)
        {
            return db.Admins.Find(id);
        }

        public Admin GetByEmail(string email)
        {
            return db.Admins
                     .FirstOrDefault(a => a.Email == email);
        }

        public bool Update(Admin a)
        {
            var exobj = db.Admins.Find(a.Id);

            if (exobj == null)
            {
                return false;
            }

            db.Entry(exobj).CurrentValues.SetValues(a);
            return db.SaveChanges() > 0;
        }

        public bool Delete(int id)
        {
            var exobj = db.Admins.Find(id);

            if (exobj == null)
            {
                return false;
            }

            db.Admins.Remove(exobj);
            return db.SaveChanges() > 0;
        }
    }
}
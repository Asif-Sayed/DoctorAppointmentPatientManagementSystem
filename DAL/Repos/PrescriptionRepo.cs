using DAL.EF;
using DAL.EF.Tables;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace DAL.Repos
{
    public class PrescriptionRepo
    {
        DoctorAppointmentDbContext db;

        public PrescriptionRepo(DoctorAppointmentDbContext db)
        {
            this.db = db;
        }

        public bool Create(Prescription p)
        {
            db.Prescriptions.Add(p);
            return db.SaveChanges() > 0;
        }

        public List<Prescription> Get()
        {
            return db.Prescriptions
                     .Include(p => p.Appointment)
                     .ToList();
        }

        public Prescription Get(int id)
        {
            return db.Prescriptions
                     .Include(p => p.Appointment)
                     .FirstOrDefault(p => p.Id == id);
        }

        public bool Update(Prescription p)
        {
            var exobj = db.Prescriptions.Find(p.Id);

            if (exobj == null)
            {
                return false;
            }

            db.Entry(exobj).CurrentValues.SetValues(p);
            return db.SaveChanges() > 0;
        }

        public bool Delete(int id)
        {
            var exobj = db.Prescriptions.Find(id);

            if (exobj == null)
            {
                return false;
            }

            db.Prescriptions.Remove(exobj);
            return db.SaveChanges() > 0;
        }

        public Prescription GetByAppointmentId(int appointmentId)
        {
            return db.Prescriptions
                     .Include(p => p.Appointment)
                     .FirstOrDefault(p => p.AppointmentId == appointmentId);
        }

        public bool IsPrescriptionExists(int appointmentId)
        {
            return db.Prescriptions
                     .Any(p => p.AppointmentId == appointmentId);
        }

        public List<Prescription> GetByDoctorId(int doctorId)
        {
            return db.Prescriptions
                     .Include(p => p.Appointment)
                     .Where(p => p.Appointment.DoctorId == doctorId)
                     .ToList();
        }

        public List<Prescription> GetByPatientId(int patientId)
        {
            return db.Prescriptions
                     .Include(p => p.Appointment)
                     .Where(p => p.Appointment.PatientId == patientId)
                     .ToList();
        }
    }
}
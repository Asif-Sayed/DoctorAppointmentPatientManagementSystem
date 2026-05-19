using DAL.EF;
using DAL.EF.Tables;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repos
{
    public class AppointmentRepo
    {
        DoctorAppointmentDbContext db;

        public AppointmentRepo(DoctorAppointmentDbContext db)
        {
            this.db = db;
        }

        public bool Create(Appointment a)
        {
            db.Appointments.Add(a);
            return db.SaveChanges() > 0;
        }

        public List<Appointment> Get()
        {
            return db.Appointments
                     .Include(a => a.Doctor)
                     .Include(a => a.Patient)
                     .ToList();
        }

        public Appointment Get(int id)
        {
            return db.Appointments
                     .Include(a => a.Doctor)
                     .Include(a => a.Patient)
                     .FirstOrDefault(a => a.Id == id);
        }

        public bool Update(Appointment a)
        {
            var exobj = db.Appointments.Find(a.Id);

            if (exobj == null)
            {
                return false;
            }

            db.Entry(exobj).CurrentValues.SetValues(a);
            return db.SaveChanges() > 0;
        }

        public bool Delete(int id)
        {
            var exobj = db.Appointments.Find(id);

            if (exobj == null)
            {
                return false;
            }

            db.Appointments.Remove(exobj);
            return db.SaveChanges() > 0;
        }

        public bool IsDoctorBusy(int doctorId, DateTime appointmentDate)
        {
            return db.Appointments.Any(a =>
                a.DoctorId == doctorId &&
                a.AppointmentDate == appointmentDate &&
                a.Status != "Cancelled"
            );
        }

        public bool ChangeStatus(int id, string status)
        {
            var exobj = db.Appointments.Find(id);

            if (exobj == null)
            {
                return false;
            }

            exobj.Status = status;
            return db.SaveChanges() > 0;
        }

        public List<Appointment> GetByPatientId(int patientId)
        {
            return db.Appointments
                     .Include(a => a.Doctor)
                     .Include(a => a.Patient)
                     .Where(a => a.PatientId == patientId)
                     .ToList();
        }

        public List<Appointment> GetByDoctorId(int doctorId)
        {
            return db.Appointments
                     .Include(a => a.Doctor)
                     .Include(a => a.Patient)
                     .Where(a => a.DoctorId == doctorId)
                     .ToList();
        }

        public List<Appointment> GetByStatus(string status)
        {
            return db.Appointments
                     .Include(a => a.Doctor)
                     .Include(a => a.Patient)
                     .Where(a => a.Status == status)
                     .ToList();
        }

        public int Count()
        {
            return db.Appointments.Count();
        }

        public int CountByStatus(string status)
        {
            return db.Appointments.Count(a => a.Status == status);
        }
    }
}

using AutoMapper;
using BLL.DTOs;
using DAL.EF.Tables;
using DAL.Repos;
using System.Collections.Generic;

namespace BLL.Services
{
    public class AppointmentService
    {
        AppointmentRepo repo;
        DoctorRepo doctorRepo;
        Mapper mapper;

        public AppointmentService(AppointmentRepo repo, DoctorRepo doctorRepo)
        {
            this.repo = repo;
            this.doctorRepo = doctorRepo;
            mapper = MapperConfig.GetMapper();
            
        }

        public List<AppointmentDTO> Get()
        {
            var data = repo.Get();
            var res = mapper.Map<List<AppointmentDTO>>(data);
            return res;
        }

        public AppointmentDTO Get(int id)
        {
            var data = repo.Get(id);
            var res = mapper.Map<AppointmentDTO>(data);
            return res;
        }

        public bool Create(AppointmentDTO a)
        {
            var doctor = doctorRepo.Get(a.DoctorId);

            if (doctor == null)
            {
                return false;
            }

            var appointmentDay = a.AppointmentDate.DayOfWeek.ToString();

            if (!doctor.AvailableDays.Contains(appointmentDay))
            {
                return false;
            }

            if (repo.IsDoctorBusy(a.DoctorId, a.AppointmentDate))
            {
                return false;
            }

            if (string.IsNullOrEmpty(a.Status))
            {
                a.Status = "Pending";
            }

            var data = mapper.Map<Appointment>(a);
            var res = repo.Create(data);
            return res;
        }

        public bool Update(AppointmentDTO a)
        {
            var data = mapper.Map<Appointment>(a);
            var res = repo.Update(data);
            return res;
        }

        public bool Delete(int id)
        {
            return repo.Delete(id);
        }

        public bool ChangeStatus(int id, string status)
        {
            return repo.ChangeStatus(id, status);
        }

        public List<AppointmentDTO> GetByPatientId(int patientId)
        {
            var data = repo.GetByPatientId(patientId);
            var res = mapper.Map<List<AppointmentDTO>>(data);
            return res;
        }

        public List<AppointmentDTO> GetByDoctorId(int doctorId)
        {
            var data = repo.GetByDoctorId(doctorId);
            var res = mapper.Map<List<AppointmentDTO>>(data);
            return res;
        }

        public List<AppointmentDTO> GetByStatus(string status)
        {
            var data = repo.GetByStatus(status);
            var res = mapper.Map<List<AppointmentDTO>>(data);
            return res;
        }
    }
}
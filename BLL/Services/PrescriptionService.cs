using AutoMapper;
using BLL.DTOs;
using DAL.EF.Tables;
using DAL.Repos;
using System.Collections.Generic;

namespace BLL.Services
{
    public class PrescriptionService
    {
        PrescriptionRepo repo;
        Mapper mapper;

        public PrescriptionService(PrescriptionRepo repo)
        {
            this.repo = repo;
            mapper = MapperConfig.GetMapper();
        }

        public List<PrescriptionDTO> Get()
        {
            var data = repo.Get();
            var res = mapper.Map<List<PrescriptionDTO>>(data);
            return res;
        }

        public PrescriptionDTO Get(int id)
        {
            var data = repo.Get(id);
            var res = mapper.Map<PrescriptionDTO>(data);
            return res;
        }

        public bool Create(PrescriptionDTO p)
        {
            if (repo.IsPrescriptionExists(p.AppointmentId))
            {
                return false;
            }

            var data = mapper.Map<Prescription>(p);
            var res = repo.Create(data);
            return res;
        }

        public bool Update(PrescriptionDTO p)
        {
            var data = mapper.Map<Prescription>(p);
            var res = repo.Update(data);
            return res;
        }

        public bool Delete(int id)
        {
            return repo.Delete(id);
        }

        public PrescriptionDTO GetByAppointmentId(int appointmentId)
        {
            var data = repo.GetByAppointmentId(appointmentId);
            var res = mapper.Map<PrescriptionDTO>(data);
            return res;
        }

        public List<PrescriptionDTO> GetByDoctorId(int doctorId)
        {
            var data = repo.GetByDoctorId(doctorId);
            var res = mapper.Map<List<PrescriptionDTO>>(data);
            return res;
        }

        public List<PrescriptionDTO> GetByPatientId(int patientId)
        {
            var data = repo.GetByPatientId(patientId);
            var res = mapper.Map<List<PrescriptionDTO>>(data);
            return res;
        }
    }
}
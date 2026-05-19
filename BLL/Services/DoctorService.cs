using AutoMapper;
using BLL.DTOs;
using BLL.Helpers;
using DAL.EF.Tables;
using DAL.Repos;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services
{
    public class DoctorService
    {
        DoctorRepo repo;
        Mapper mapper;

        public DoctorService(DoctorRepo repo)
        {
            this.repo = repo;
            mapper = MapperConfig.GetMapper();
        }

        public List<DoctorDTO> Get()
        {
            var data = repo.Get();
            var res = mapper.Map<List<DoctorDTO>>(data);
            return res;
        }

        public DoctorDTO Get(int id)
        {
            var data = repo.Get(id);
            var res = mapper.Map<DoctorDTO>(data);
            return res;
        }

        public bool Create(DoctorDTO d)
        {
            d.Password = PasswordHelper.HashPassword(d.Password);

            var data = mapper.Map<Doctor>(d);
            var res = repo.Create(data);
            return res;
        }

        public bool Update(DoctorDTO d)
        {
            var oldData = repo.Get(d.Id);

            if (oldData == null)
            {
                return false;
            }

            if (d.Password == oldData.Password)
            {
                d.Password = oldData.Password;
            }
            else
            {
                d.Password = PasswordHelper.HashPassword(d.Password);
            }

            var data = mapper.Map<Doctor>(d);
            var res = repo.Update(data);
            return res;
        }

        public bool Delete(int id)
        {
            return repo.Delete(id);
        }

        public List<DoctorDTO> SearchBySpecialization(string specialization)
        {
            var data = repo.SearchBySpecialization(specialization);
            var res = mapper.Map<List<DoctorDTO>>(data);
            return res;
        }

        public List<string> GetSpecializations()
        {
            return repo.GetSpecializations();
        }
    }
}

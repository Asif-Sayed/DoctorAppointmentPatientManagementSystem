using AutoMapper;
using BLL.DTOs;
using BLL.Helpers;
using DAL.EF.Tables;
using DAL.Repos;
using System.Collections.Generic;

namespace BLL.Services
{
    public class AdminService
    {
        AdminRepo repo;
        Mapper mapper;

        public AdminService(AdminRepo repo)
        {
            this.repo = repo;
            mapper = MapperConfig.GetMapper();
        }

        public bool Create(AdminDTO a)
        {
            a.Password = PasswordHelper.HashPassword(a.Password);

            var data = mapper.Map<Admin>(a);
            var res = repo.Create(data);
            return res;
        }

        public List<AdminDTO> Get()
        {
            var data = repo.Get();
            var res = mapper.Map<List<AdminDTO>>(data);
            return res;
        }

        public AdminDTO Get(int id)
        {
            var data = repo.Get(id);
            var res = mapper.Map<AdminDTO>(data);
            return res;
        }

        public AdminDTO GetByEmail(string email)
        {
            var data = repo.GetByEmail(email);
            var res = mapper.Map<AdminDTO>(data);
            return res;
        }

        public bool Update(AdminDTO a)
        {
            var existingAdmin = repo.Get(a.Id);

            if (existingAdmin == null)
            {
                return false;
            }

            if (string.IsNullOrEmpty(a.Password))
            {
                a.Password = existingAdmin.Password;
            }
            else
            {
                a.Password = PasswordHelper.HashPassword(a.Password);
            }

            var data = mapper.Map<Admin>(a);
            var res = repo.Update(data);
            return res;
        }

        public bool Delete(int id)
        {
            return repo.Delete(id);
        }
    }
}
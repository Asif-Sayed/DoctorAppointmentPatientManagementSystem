using AutoMapper;
using BLL.DTOs;
using BLL.Helpers;
using DAL.EF.Tables;
using DAL.Repos;
using System;
using System.Collections.Generic;//List<PatientDTO> use korar jonno.
using System.Text;

namespace BLL.Services

{
    public class PatientService
    {
        PatientRepo repo;
        Mapper mapper;

        public PatientService(PatientRepo repo)
        {
            this.repo = repo;
            mapper = MapperConfig.GetMapper();
        }

        public List<PatientDTO> Get()
        {
            var data = repo.Get();
            var res = mapper.Map<List<PatientDTO>>(data);
            return res;
        }

        public PatientDTO Get(int id)
        {
            var data = repo.Get(id);
            var res = mapper.Map<PatientDTO>(data);
            return res;
        }

        public bool Create(PatientDTO p)
        {
            p.Password = PasswordHelper.HashPassword(p.Password);

            var data = mapper.Map<Patient>(p);
            var res = repo.Create(data);
            return res;
        }

        public bool Update(PatientDTO p)
        {
            var oldData = repo.Get(p.Id);

            if (oldData == null)
            {
                return false;
            }

            if (p.Password == oldData.Password)
            {
                p.Password = oldData.Password;
            }
            else
            {
                p.Password = PasswordHelper.HashPassword(p.Password);
            }

            var data = mapper.Map<Patient>(p);
            var res = repo.Update(data);
            return res;
        }

        public bool Delete(int id)
        {
            return repo.Delete(id);
        }
    }

    //public class PatientService
    //{
    //    PatientRepo repo;
    //    Mapper mapper;

    //    //Jokhon PatientService object create hobe, tokhon PatientRepo ekhane ashbe.
    //    public PatientService(PatientRepo repo)
    //    {
    //        this.repo = repo;
    //        mapper = MapperConfig.GetMapper();
    //    }

    //    //sob patient list controller e pathano.
    //    public List<PatientDTO> Get()
    //    {
    //        var data = repo.Get();//database theke sob patient niye ashe.
    //        var res = mapper.Map<List<DTOs.PatientDTO>>(data);//Eta List<Patient> ke convert kore List<PatientDTO> banay.
    //        return res;//Finally DTO list controller e return kore.Controller ei data View te pathabe.
    //    }
    //    //Ei method er kaj holo specific ekjon patient er data ana
    //    public PatientDTO Get(int id)
    //    {
    //        var data = repo.Get(id);
    //        var res = mapper.Map<PatientDTO>(data);
    //        return res;
    //    }

    //    //Ei method er kaj holo new patient create kora.
    //    public bool Create(PatientDTO p)
    //    {
    //        var data = mapper.Map<Patient>(p);//Eta PatientDTO ke Patient entity te convert kore.
    //        var res = repo.Create(data);//Eta repo er Create method call kore.
    //        return res;//Insert successful hole true, na hole false return kore.
    //    }

    //    public bool Update(PatientDTO p)//Eta repo te update er jonno pathay.
    //    {
    //        var data = mapper.Map<Patient>(p);
    //        var res = repo.Update(data);//Eta repo te update er jonno pathay.
    //        return res;
    //    }

    //    //Ei method er kaj holo specific ekjon patient er data delete kora.
    //    public bool Delete(int id)
    //    {
    //        var data = repo.Delete(id);
    //        return repo.Delete(id);//Eta direct repo er Delete method call kore.
    //    }




    //}



}

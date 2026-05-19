using AutoMapper;
using BLL.DTOs;
using DAL.EF.Tables;

namespace BLL
{
    public class MapperConfig//  cfg.CreateMap<Doctor, DoctorDTO>();
                             //cfg.CreateMap<DoctorDTO, Doctor>();
                             //g.CreateMap<DTOs.DoctorDTO, DAL.EF.Tables.Doctor>().ReverseMap();

    {
        public static MapperConfiguration config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<DoctorDTO, Doctor>().ReverseMap();

            cfg.CreateMap<PatientDTO, Patient>().ReverseMap();

            cfg.CreateMap<AppointmentDTO, Appointment>().ReverseMap();

            cfg.CreateMap<PrescriptionDTO, Prescription>().ReverseMap();
            cfg.CreateMap<AdminDTO, Admin>().ReverseMap();
            
        });

        public static Mapper GetMapper()
        {
            return new Mapper(config);
        }
    }
}

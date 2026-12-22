using AutoMapper;
using ClinicManagement.DTOs.Clinics;
using ClinicManagement.Entities;

namespace ClinicManagement.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<Clinic, ClinicDto>();
            CreateMap<CreateClinicDto, Clinic>();
            CreateMap<UpdateClinicDto, Clinic>();
        }
    }
}

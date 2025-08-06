using AutoMapper;
using DataAcces.Entities;
using Service.Incident.DTOs;
using Service.PriorityServices.DTOs;
using Service.StateIncidentTechnicalServices.DTOs;
using Service.TechnicalServices.DTOs;
using Service.UserServices.DTOs;

namespace NEO_Tecnologias_Monolith.MappConf
{
    public class MappConfiguration : Profile
    {
        public MappConfiguration()
        {
            CreateMap<StateIncidentTechnical, StateIncidentTechnicalDTO>();
            CreateMap<User, UserDTO>();
            CreateMap<Technical, TechnicalDTO>();
            CreateMap<Priority, PriorityDTO>();
            CreateMap<IncidentTechnical, IncidentDTO>();
            CreateMap<IncidentDTO, IncidentTechnical>();
        }
    }
}
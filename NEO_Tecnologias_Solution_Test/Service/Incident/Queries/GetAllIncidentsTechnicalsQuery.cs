using AutoMapper;
using DataAccess.Contracts;
using MediatR;
using Service.Incident.DTOs;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace Service.Incident.Queries
{
    public class GetAllIncidentsTechnicalsQuery
        : IRequestHandler<GetAllIncidentsRequestDTO, GetAllIncidentsResponseDTO>
    {
        private readonly IIncidentTechnicalRepository _incidentRepository;
        private readonly IMapper _mapper;

        public GetAllIncidentsTechnicalsQuery(IMapper mapper,
            IIncidentTechnicalRepository incidentRepository)
                => (_incidentRepository, _mapper) = (incidentRepository, mapper);

        public Task<GetAllIncidentsResponseDTO> Handle(
            GetAllIncidentsRequestDTO request, CancellationToken cancellationToken)
        {
            try
            {
                var incidentsResult = new List<IncidentsResponseDTO>();
                var incidents = _incidentRepository.FindAll();

                if (incidents.Any())
                {
                    foreach (var item in incidents)
                    {
                        incidentsResult.Add(new IncidentsResponseDTO()
                        {
                            Title = item.Title,
                            Description = item.Description,
                            Priority = item.Priority.Name,
                            StateIncidentTechnical = item.StateIncidentTechnical.Name,
                            TechnicalNamesAndLastNames 
                                = item.Technical.Names + " " + item.Technical.LastNames,
                            UserNamesAndLastNames = item.User.Names + " " + item.User.LastNames
                        });
                    }

                    return Task.FromResult(new GetAllIncidentsResponseDTO()
                    {
                        Incidents = incidentsResult,
                        StatusCode = HttpStatusCode.OK,
                        Succeeded = true
                    });
                }

                return Task.FromResult(new GetAllIncidentsResponseDTO()
                {
                    StatusCode = HttpStatusCode.NotFound,
                    MessageCustom = "No se encontró data.",
                    Succeeded = false
                });
            }
            catch (System.Exception ex)
            {
                throw;
            }            
        }
    }
}
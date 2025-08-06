using AutoMapper;
using DataAcces.Entities;
using DataAccess.Contracts;
using MediatR;
using Service.Incident.DTOs;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace Service.Incident.Commands
{
    public class CreateIncidentCommand
        : IRequestHandler<CreateIncidentRequestDto, CreateIncidentResponseDTO>
    {
        private readonly IIncidentTechnicalRepository _incidentRepository;
        private readonly IMapper _mapper;

        public CreateIncidentCommand(IMapper mapper,
            IIncidentTechnicalRepository incidentRepository)
                => (_incidentRepository, _mapper) = (incidentRepository, mapper);

        public async Task<CreateIncidentResponseDTO> Handle(
            CreateIncidentRequestDto request, CancellationToken cancellationToken)
        {
            IncidentTechnical incident = _mapper.Map<IncidentTechnical>(request.Incident);
            _incidentRepository.Add(incident);
            int commitResult = await _incidentRepository.CommitInIncidentTechnicalAsync();

            if (commitResult > 0)
                return new CreateIncidentResponseDTO()
                {
                    Incident = _mapper.Map<IncidentDTO>(incident),
                    StatusCode = HttpStatusCode.OK,
                    Succeeded = true
                };
            else
                return new CreateIncidentResponseDTO()
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    MessageCustom = "No se pudo registrar la información",
                    Succeeded = false
                };          
        }
    }
}
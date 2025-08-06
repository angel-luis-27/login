using AutoMapper;
using DataAccess.Contracts;
using MediatR;
using Service.StateIncidentTechnicalServices.DTOs;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace Service.StateIncidentTechnicalServices.Queries
{
    public class GetAllStatesIncidentsTechnicalsQuery : IRequestHandler<
        GetAllStatesIncidentsTechnicalsRequestDTO, GetAllStatesIncidentsTechnicalsResponseDTO>
    {
        private readonly IStateIncidentTechnicalRepository _stateIncidentTechnicalRepository;
        private readonly IMapper _mapper;

        public GetAllStatesIncidentsTechnicalsQuery(IMapper mapper,
            IStateIncidentTechnicalRepository stateIncidentTechnicalRepository)
                => (_stateIncidentTechnicalRepository, _mapper) 
                    = 
                   (stateIncidentTechnicalRepository, mapper);

        public async Task<GetAllStatesIncidentsTechnicalsResponseDTO> Handle(
            GetAllStatesIncidentsTechnicalsRequestDTO request, CancellationToken cancellationToken)
        {
            var stateIncidentTechnical = await _stateIncidentTechnicalRepository.FindAllAsync();
            if (stateIncidentTechnical.Any())
            {
                var stateIncidentTechnicalResult = _mapper.Map<List<StateIncidentTechnicalDTO>>(
                    stateIncidentTechnical.ToList());
                return new GetAllStatesIncidentsTechnicalsResponseDTO()
                {
                    StatesIncidentsTechnicals = stateIncidentTechnicalResult,
                    StatusCode = HttpStatusCode.OK,
                    Succeeded = true
                };
            }

            return new GetAllStatesIncidentsTechnicalsResponseDTO()
            {
                StatusCode = HttpStatusCode.NotFound,
                MessageCustom = "No se encontró data.",
                Succeeded = false
            };
        }
    }
}
using AutoMapper;
using DataAccess.Contracts;
using MediatR;
using Service.PriorityServices.DTOs;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace Service.PriorityServices.Queries
{
    public class GetAllPrioritiesQuery : IRequestHandler<GetAllPrioritysRequestDTO,
        GetAllPrioritysResponseDTO>
    {
        private readonly IPriorityRepository _priorityRepository;
        private readonly IMapper _mapper;

        public GetAllPrioritiesQuery(IMapper mapper,
            IPriorityRepository priorityRepository)
                => (_priorityRepository, _mapper) = (priorityRepository, mapper);

        public async Task<GetAllPrioritysResponseDTO> Handle(
            GetAllPrioritysRequestDTO request, CancellationToken cancellationToken)
        {
            var priorities = await _priorityRepository.FindAllAsync();
            if (priorities.Any())
            {
                var prioritiesResult = _mapper.Map<List<PriorityDTO>>(priorities.ToList());
                return new GetAllPrioritysResponseDTO()
                {
                    Priorities = prioritiesResult,
                    StatusCode = HttpStatusCode.OK,
                    Succeeded = true
                };
            }

            return new GetAllPrioritysResponseDTO()
            {
                StatusCode = HttpStatusCode.NotFound,
                MessageCustom = "No se encontró data.",
                Succeeded = false
            };
        }
    }
}
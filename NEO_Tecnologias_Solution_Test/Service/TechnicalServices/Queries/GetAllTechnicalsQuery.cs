using AutoMapper;
using DataAccess.Contracts;
using MediatR;
using Service.TechnicalServices.DTOs;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace Service.TechnicalServices.Queries
{
    public class GetAllTechnicalsQuery : IRequestHandler<GetAllTechnicalsRequestDTO,
        GetAllTechnicalsResponseDTO>
    {
        private readonly ITechnicalRepository _technicalRepository;
        private readonly IMapper _mapper;

        public GetAllTechnicalsQuery(IMapper mapper,
            ITechnicalRepository technicalRepository)
                => (_technicalRepository, _mapper) = (technicalRepository, mapper);

        public async Task<GetAllTechnicalsResponseDTO> Handle(
            GetAllTechnicalsRequestDTO request, CancellationToken cancellationToken)
        {
            var technicals = await _technicalRepository.FindAllAsync();
            if (technicals.Any())
            {
                var technicalsResult = _mapper.Map<List<TechnicalDTO>>(technicals.ToList());
                return new GetAllTechnicalsResponseDTO()
                {
                    Technicals = technicalsResult,
                    StatusCode = HttpStatusCode.OK,
                    Succeeded = true
                };
            }

            return new GetAllTechnicalsResponseDTO()
            {
                StatusCode = HttpStatusCode.NotFound,
                MessageCustom = "No se encontró data.",
                Succeeded = false
            };
        }
    }
}
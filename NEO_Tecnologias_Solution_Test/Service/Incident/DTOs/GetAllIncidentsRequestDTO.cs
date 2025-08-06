using MediatR;

namespace Service.Incident.DTOs
{
    public class GetAllIncidentsRequestDTO 
        : IRequest<GetAllIncidentsResponseDTO>
    {
    }
}
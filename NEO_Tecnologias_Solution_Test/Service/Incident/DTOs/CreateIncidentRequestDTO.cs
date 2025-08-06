using MediatR;

namespace Service.Incident.DTOs
{
    public class CreateIncidentRequestDto 
        : IRequest<CreateIncidentResponseDTO>
    {
        public IncidentDTO Incident { get; set; }
    }
}
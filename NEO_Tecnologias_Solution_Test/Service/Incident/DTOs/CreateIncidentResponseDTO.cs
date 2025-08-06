using Service.Commons;

namespace Service.Incident.DTOs
{
    public class CreateIncidentResponseDTO : CommonResponse
    {
        public IncidentDTO Incident { get; set; }
    }
}
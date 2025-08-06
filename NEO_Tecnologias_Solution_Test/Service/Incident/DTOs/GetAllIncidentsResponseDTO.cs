using Service.Commons;
using System.Collections.Generic;

namespace Service.Incident.DTOs
{
    public class GetAllIncidentsResponseDTO : CommonResponse
    {
        public List<IncidentsResponseDTO> Incidents { get; set; }
    }
}
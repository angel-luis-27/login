using Service.Commons;
using System.Collections.Generic;

namespace Service.StateIncidentTechnicalServices.DTOs
{
    public class GetAllStatesIncidentsTechnicalsResponseDTO : CommonResponse
    {
        public List<StateIncidentTechnicalDTO> StatesIncidentsTechnicals { get; set; }
    }
}
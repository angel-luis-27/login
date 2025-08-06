using Service.Commons;
using System.Collections.Generic;

namespace Service.TechnicalServices.DTOs
{
    public class GetAllTechnicalsResponseDTO : CommonResponse
    {
        public List<TechnicalDTO> Technicals { get; set; }
    }
}
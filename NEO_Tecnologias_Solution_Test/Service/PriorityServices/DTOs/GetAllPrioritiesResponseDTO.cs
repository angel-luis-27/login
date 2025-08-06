using Service.Commons;
using System.Collections.Generic;

namespace Service.PriorityServices.DTOs
{
    public class GetAllPrioritysResponseDTO : CommonResponse
    {
        public List<PriorityDTO> Priorities { get; set; }
    }
}
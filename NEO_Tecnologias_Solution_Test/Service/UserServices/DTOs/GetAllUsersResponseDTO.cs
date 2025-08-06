using Service.Commons;
using System.Collections.Generic;

namespace Service.UserServices.DTOs
{
    public class GetAllUsersResponseDTO : CommonResponse
    {
        public List<UserDTO> Users { get; set; }
    }
}
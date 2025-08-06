using Service.Commons;

namespace Service.LoginService.DTOs
{
    public class GetUserByCedulaResponseDTO : CommonResponse
    {
        public UserLoginDTO UserLogin { get; set; }
    }
}
using MediatR;

namespace Service.LoginService.DTOs
{
    public class GetUserByCedulaRequestDTO 
        : IRequest<GetUserByCedulaResponseDTO>
    {
        public UserLoginDTO UserLogin { get; set; }
    }
}
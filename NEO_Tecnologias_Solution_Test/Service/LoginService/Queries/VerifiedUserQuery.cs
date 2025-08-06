using MediatR;
using Service.LoginService.DTOs;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace Service.LoginService.Queries
{
    public class VerifiedUserQuery : IRequestHandler<GetUserByCedulaRequestDTO,
        GetUserByCedulaResponseDTO>
    {
        public Task<GetUserByCedulaResponseDTO> Handle(GetUserByCedulaRequestDTO request,
            CancellationToken cancellationToken)
        {
            if (request.UserLogin.Identification == 12345678)
            {
                if (request.UserLogin.Password.Equals("Luis1234*"))
                {
                    return Task.FromResult(new GetUserByCedulaResponseDTO()
                    {
                        UserLogin = new UserLoginDTO()
                        {
                            Identification = request.UserLogin.Identification,
                            Password = string.Empty,
                        },
                        StatusCode = HttpStatusCode.OK,
                        Succeeded = true
                    });
                }
            }

            return Task.FromResult(new GetUserByCedulaResponseDTO()
            {
                StatusCode = HttpStatusCode.NotFound,
                MessageCustom = "No se encontró data.",
                Succeeded = false
            });
        }
    }
}
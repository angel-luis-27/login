using AutoMapper;
using DataAccess.Contracts;
using MediatR;
using Service.UserServices.DTOs;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace Service.UserServices.Queries
{
    public class GetAllUsersQuery : IRequestHandler<GetAllUsersRequestDTO,
        GetAllUsersResponseDTO>
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public GetAllUsersQuery(IMapper mapper,
            IUserRepository userRepository)
                => (_userRepository, _mapper) = (userRepository, mapper);

        public async Task<GetAllUsersResponseDTO> Handle(
            GetAllUsersRequestDTO request, CancellationToken cancellationToken)
        {
            var users = await _userRepository.FindAllAsync();
            if (users.Any())
            {
                var usersResult = _mapper.Map<List<UserDTO>>(users.ToList());
                return new GetAllUsersResponseDTO()
                {
                    Users = usersResult,
                    StatusCode = HttpStatusCode.OK,
                    Succeeded = true
                };
            }

            return new GetAllUsersResponseDTO()
            {
                StatusCode = HttpStatusCode.NotFound,
                MessageCustom = "No se encontró data.",
                Succeeded = false
            };
        }
    }
}
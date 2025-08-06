using MediatR;
using Service.UserServices.DTOs;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace NEO_Tecnologias_Monolith.Controllers
{
    public class UserController : Controller
    {
        private readonly IMediator _mediator;

        public UserController(IMediator mediator)
            => _mediator = mediator;

        [HttpGet]
        public async Task<JsonResult> GetAllUsers()
        {
            var result = await _mediator.Send(new GetAllUsersRequestDTO())
                ?? new GetAllUsersResponseDTO();

            return Json(result, JsonRequestBehavior.AllowGet);
        }
    }
}
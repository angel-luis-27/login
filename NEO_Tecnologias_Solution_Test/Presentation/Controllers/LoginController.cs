using MediatR;
using Service.LoginService.DTOs;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace NEO_Tecnologias_Monolith.Controllers
{
    public class LoginController : Controller
    {
        private readonly IMediator _mediator;

        public LoginController(IMediator mediator)
            => _mediator = mediator;

        [HttpPost]
        public async Task<JsonResult> AuthUser(GetUserByCedulaRequestDTO user)
        {
            var result = await _mediator.Send(user) ?? new GetUserByCedulaResponseDTO();
            return Json(result, JsonRequestBehavior.AllowGet);
        }
    }
}
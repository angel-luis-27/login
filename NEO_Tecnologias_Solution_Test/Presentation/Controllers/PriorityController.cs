using MediatR;
using Service.PriorityServices.DTOs;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace NEO_Tecnologias_Monolith.Controllers
{
    public class PriorityController : Controller
    {
        private readonly IMediator _mediator;

        public PriorityController(IMediator mediator)
            => _mediator = mediator;

        [HttpGet]
        public async Task<JsonResult> GetAllPriorities()
        {
            var result = await _mediator.Send(new GetAllPrioritysRequestDTO())
                ?? new GetAllPrioritysResponseDTO();

            return Json(result, JsonRequestBehavior.AllowGet);
        }
    }
}
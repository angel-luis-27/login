using MediatR;
using Service.StateIncidentTechnicalServices.DTOs;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace NEO_Tecnologias_Monolith.Controllers
{
    public class StateIncidentTechnicalController : Controller
    {
        private readonly IMediator _mediator;

        public StateIncidentTechnicalController(IMediator mediator)
            => (_mediator) = (mediator);

        [HttpGet]
        public async Task<JsonResult> GetAllStatesIncidentsTechnicals()
        {            
            var result = await _mediator.Send(
                new GetAllStatesIncidentsTechnicalsRequestDTO()) 
                    ?? new GetAllStatesIncidentsTechnicalsResponseDTO();

            return Json(result, JsonRequestBehavior.AllowGet);
        }
    }
}
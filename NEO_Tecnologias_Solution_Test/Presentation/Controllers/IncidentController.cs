using MediatR;
using Service.Incident.DTOs;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace NEO_Tecnologias_Monolith.Controllers
{
    public class IncidentController : Controller
    {
        private readonly IMediator _mediator;

        public IncidentController(IMediator mediator)
            => _mediator = mediator;

        [HttpPost]
        public async Task<JsonResult> CreateIncident(CreateIncidentRequestDto request)
        {
            var result = await _mediator.Send(request) ?? new CreateIncidentResponseDTO();
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public async Task<JsonResult> GetAllIncidents()
        {
            var result = await _mediator.Send(new GetAllIncidentsRequestDTO()) 
                ?? new GetAllIncidentsResponseDTO();

            return Json(result, JsonRequestBehavior.AllowGet);
        }
    }
}